using GestionResiduosMunicipal.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionResiduosMunicipal.Controllers
{
    public class RutasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RutasController(ApplicationDbContext context)
        {
            _context = context;
        }


        // Mostrar todas las rutas
        public async Task<IActionResult> Index()
        {
            var rutas = await _context.Rutas
                .ToListAsync();

            return View(rutas);
        }


        // Ver detalle de una ruta
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }


            var ruta = await _context.Rutas
                .FirstOrDefaultAsync(r => r.IdRuta == id);


            if (ruta == null)
            {
                return NotFound();
            }


            return View(ruta);
        }
    }
}