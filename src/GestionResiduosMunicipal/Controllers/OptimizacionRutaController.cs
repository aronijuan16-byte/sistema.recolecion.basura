using GestionResiduosMunicipal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionResiduosMunicipal.Controllers
{
    [Authorize(Roles = "admin")]
    public class OptimizacionRutaController : Controller
    {
        private readonly OptimizacionRutaService _service;


        public OptimizacionRutaController(OptimizacionRutaService service)
        {
            _service = service;
        }



        public async Task<IActionResult> Index()
        {
            var resultado = await _service.ObtenerRutaOptimizada();


            ViewBag.Camion = resultado.Camion;

            ViewBag.Ruta = resultado.Ruta;


            return View();
        }
    }
}