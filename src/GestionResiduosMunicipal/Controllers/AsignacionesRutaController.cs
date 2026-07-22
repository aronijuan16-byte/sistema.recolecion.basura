using GestionResiduosMunicipal.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionResiduosMunicipal.Controllers
{
    public class AsignacionesRutaController : Controller
    {
        private readonly ApplicationDbContext _context;


        public AsignacionesRutaController(ApplicationDbContext context)
        {
            _context = context;
        }



        // LISTAR ASIGNACIONES
        public async Task<IActionResult> Index()
        {
            var asignaciones = await _context.AsignacionesRuta
                .Include(a => a.Camion)
                .Include(a => a.Ruta)
                .ToListAsync();


            return View(asignaciones);
        }



        // DETALLE DE ASIGNACIÓN
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }


            var asignacion = await _context.AsignacionesRuta
                .Include(a => a.Camion)
                .Include(a => a.Ruta)
                .FirstOrDefaultAsync(a => a.IdAsignacion == id);



            if (asignacion == null)
            {
                return NotFound();
            }


            return View(asignacion);
        }
    }
}