using System.Security.Claims;
using GestionResiduosMunicipal.Data;
using GestionResiduosMunicipal.Models;
using GestionResiduosMunicipal.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionResiduosMunicipal.Controllers
{
    /// <summary>
    /// RF-01 · Gestión de Usuarios.
    /// Registro, inicio de sesión y autenticación segura para los tres
    /// roles del sistema: Ciudadano, Conductor y Administrador Municipal.
    /// </summary>
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher<Usuario> _passwordHasher;

        private static readonly string[] RolesValidos = { "ciudadano", "conductor", "admin" };

        public AccountController(ApplicationDbContext context, IPasswordHasher<Usuario> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!RolesValidos.Contains(model.Rol))
            {
                ModelState.AddModelError(nameof(model.Rol), "Tipo de cuenta inválido.");
            }

            if (model.Rol == "conductor" &&
                (string.IsNullOrWhiteSpace(model.Licencia) || string.IsNullOrWhiteSpace(model.VehiculoPlaca)))
            {
                ModelState.AddModelError(string.Empty, "Licencia y placa de vehículo son obligatorias para conductores.");
            }

            var emailExiste = await _context.Usuarios.AnyAsync(u => u.Email == model.Email);
            if (emailExiste)
            {
                ModelState.AddModelError(nameof(model.Email), "Ya existe una cuenta registrada con este correo.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var usuario = new Usuario
            {
                Nombre = model.Nombre,
                Email = model.Email.Trim().ToLowerInvariant(),
                Rol = model.Rol,
                Telefono = model.Telefono,
                FechaRegistro = DateTime.Now,
                Activo = true
            };
            // El hash se calcula sobre el propio objeto Usuario (patrón ASP.NET Core Identity)
            usuario.PasswordHash = _passwordHasher.HashPassword(usuario, model.Password);

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.Usuarios.Add(usuario);
                await _context.SaveChangesAsync();

                switch (model.Rol)
                {
                    case "ciudadano":
                        _context.Ciudadanos.Add(new Ciudadano
                        {
                            IdUsuario = usuario.IdUsuario,
                            Verificado = false
                        });
                        break;

                    case "conductor":
                        _context.Conductores.Add(new Conductor
                        {
                            IdUsuario = usuario.IdUsuario,
                            Licencia = model.Licencia!,
                            VehiculoPlaca = model.VehiculoPlaca!,
                            ZonaAsignada = model.ZonaAsignada,
                            Disponibilidad = true
                        });
                        break;

                    case "admin":
                        _context.Administradores.Add(new Administrador
                        {
                            IdUsuario = usuario.IdUsuario,
                            Area = model.Area,
                            NivelAcceso = 1
                        });
                        break;
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                ModelState.AddModelError(string.Empty, "Ocurrió un error al crear la cuenta. Intente nuevamente.");
                return View(model);
            }

            await IniciarSesionAsync(usuario, rememberMe: false);
            TempData["Mensaje"] = "Cuenta creada correctamente. ¡Bienvenido!";
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                ViewData["ReturnUrl"] = returnUrl;
                return View(model);
            }

            var email = model.Email.Trim().ToLowerInvariant();
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);

            var credencialesInvalidas = usuario == null || !usuario.Activo;
            if (!credencialesInvalidas)
            {
                var resultado = _passwordHasher.VerifyHashedPassword(usuario!, usuario!.PasswordHash, model.Password);
                credencialesInvalidas = resultado == PasswordVerificationResult.Failed;

                // Si el hasher recomienda re-hashear (p. ej. tras cambiar parámetros), lo actualizamos.
                if (resultado == PasswordVerificationResult.SuccessRehashNeeded)
                {
                    usuario.PasswordHash = _passwordHasher.HashPassword(usuario, model.Password);
                    await _context.SaveChangesAsync();
                }
            }

            if (credencialesInvalidas)
            {
                ModelState.AddModelError(string.Empty, "Correo o contraseña incorrectos.");
                ViewData["ReturnUrl"] = returnUrl;
                return View(model);
            }

            await IniciarSesionAsync(usuario!, model.RememberMe);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult AccessDenied() => View();

        private async Task IniciarSesionAsync(Usuario usuario, bool rememberMe)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
                new(ClaimTypes.Name, usuario.Nombre),
                new(ClaimTypes.Email, usuario.Email),
                new(ClaimTypes.Role, usuario.Rol)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = rememberMe,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddDays(rememberMe ? 30 : 1)
                });
        }
    }
}
