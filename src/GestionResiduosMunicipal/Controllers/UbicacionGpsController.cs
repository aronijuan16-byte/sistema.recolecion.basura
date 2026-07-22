using GestionResiduosMunicipal.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionResiduosMunicipal.Controllers
{
    public class UbicacionGpsController : Controller
    {
        private readonly ApplicationDbContext _context;


        public UbicacionGpsController(ApplicationDbContext context)
        {
            _context = context;
        }



        // LISTAR UBICACIONES GPS
        public async Task<IActionResult> Index()
        {
            var ubicaciones = await _context.UbicacionesGps
                .Include(u => u.Camion)
                .ToListAsync();


            return View(ubicaciones);
        }



        // DETALLE DE UBICACIÓN
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }



            var ubicacion = await _context.UbicacionesGps
                .Include(u => u.Camion)
                .FirstOrDefaultAsync(u => u.IdGps == id);



            if (ubicacion == null)
            {
                return NotFound();
            }


            return View(ubicacion);
        }
    }
}