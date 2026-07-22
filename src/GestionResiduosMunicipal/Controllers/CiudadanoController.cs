using System.Security.Claims;
using GestionResiduosMunicipal.Data;
using GestionResiduosMunicipal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionResiduosMunicipal.Controllers
{
    /// <summary>
    /// RF-02 · Geolocalización.
    /// Permite al ciudadano asociar su domicilio principal mediante
    /// geolocalización del navegador o selección directa en un mapa interactivo.
    /// </summary>
    [Authorize(Roles = "ciudadano")]
    public class CiudadanoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CiudadanoController(ApplicationDbContext context)
        {
            _context = context;
        }

        private int UsuarioIdActual =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet]
        public async Task<IActionResult> Ubicacion()
        {
            var ciudadano = await _context.Ciudadanos
                .FirstOrDefaultAsync(c => c.IdUsuario == UsuarioIdActual);

            var model = new UbicacionViewModel
            {
                Lat = ciudadano?.DomicilioLat ?? 0,
                Lng = ciudadano?.DomicilioLng ?? 0,
                DireccionTexto = ciudadano?.DireccionTexto
            };

            ViewBag.TieneUbicacion = ciudadano?.DomicilioLat != null && ciudadano?.DomicilioLng != null;
            return View(model);
        }

        /// <summary>
        /// Guarda la ubicación enviada desde el mapa interactivo (clic en el mapa)
        /// o desde el botón "Usar mi ubicación actual" (Geolocation API del navegador).
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GuardarUbicacion([FromForm] UbicacionViewModel model)
        {
            try

            {
                Console.WriteLine("ENTRO GUARDAR UBICACION");
                Console.WriteLine("========== GUARDAR UBICACION ==========");
                Console.WriteLine("Usuario actual: " + UsuarioIdActual);
                Console.WriteLine("Lat: " + model.Lat);
                Console.WriteLine("Lng: " + model.Lng);
                Console.WriteLine("Direccion: " + model.DireccionTexto);


                var ciudadano = await _context.Ciudadanos
                    .FirstOrDefaultAsync(c => c.IdUsuario == UsuarioIdActual);


                if (ciudadano == null)
                {
                    Console.WriteLine("NO EXISTE CIUDADANO");

                    return Json(new
                    {
                        exito = false,
                        mensaje = "No existe ciudadano para este usuario"
                    });
                }


                Console.WriteLine("ID CIUDADANO ENCONTRADO: " + ciudadano.IdCiudadano);



                ciudadano.DomicilioLat = model.Lat;
                ciudadano.DomicilioLng = model.Lng;
                ciudadano.DireccionTexto = model.DireccionTexto;



                var cambios = await _context.SaveChangesAsync();


                Console.WriteLine("CAMBIOS GUARDADOS: " + cambios);



                return Json(new
                {
                    exito = true,
                    mensaje = "✅ Domicilio guardado correctamente"
                });

            }
            catch (Exception ex)
            {
                Console.WriteLine("================ ERROR BD ================");
                Console.WriteLine(ex.ToString());

                return Json(new
                {
                    exito = false,
                    mensaje = ex.InnerException?.InnerException?.Message
                              ?? ex.InnerException?.Message
                              ?? ex.Message
                });
            }
        }
    }
}