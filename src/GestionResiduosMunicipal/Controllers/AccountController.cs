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
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }


        // =========================
        // LOGIN
        // =========================

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }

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


            string email = model.Email.Trim().ToLower();


            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == email);



            if (usuario == null)
            {
                ModelState.AddModelError("", "Usuario no encontrado");
                return View(model);
            }



            if (!usuario.Activo)
            {
                ModelState.AddModelError("", "Usuario desactivado");
                return View(model);
            }



            // Comparación con tu BD actual
            // password_hash actualmente tiene: 123456

            if (usuario.PasswordHash != model.Password)
            {
                ModelState.AddModelError("", "Contraseña incorrecta");
                return View(model);
            }



            await CrearSesion(usuario, model.RememberMe);



            if (!string.IsNullOrEmpty(returnUrl)
                && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }



            return RedirectToAction("Index", "Home");

        }




        // =========================
        // CREAR SESIÓN
        // =========================

        private async Task CrearSesion(Usuario usuario, bool recordar)
        {

            var claims = new List<Claim>
            {

                new Claim(
                    ClaimTypes.NameIdentifier,
                    usuario.IdUsuario.ToString()
                ),


                new Claim(
                    ClaimTypes.Name,
                    usuario.Nombre
                ),


                new Claim(
                    ClaimTypes.Email,
                    usuario.Email
                ),


                new Claim(
                    ClaimTypes.Role,
                    usuario.Rol
                )

            };



            var identidad = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );



            var principal = new ClaimsPrincipal(identidad);



            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = recordar,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddDays(
                        recordar ? 30 : 1
                    )
                });

        }




        // =========================
        // LOGOUT
        // =========================

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Logout()
        {

            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );


            return RedirectToAction("Login");

        }

    }
}