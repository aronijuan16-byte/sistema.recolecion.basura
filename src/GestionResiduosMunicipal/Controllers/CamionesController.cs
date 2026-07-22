using GestionResiduosMunicipal.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionResiduosMunicipal.Controllers
{
    public class CamionesController : Controller
    {
        private readonly ApplicationDbContext _context;


        public CamionesController(ApplicationDbContext context)
        {
            _context = context;
        }



        // LISTAR CAMIONES
        public async Task<IActionResult> Index()
        {
            var camiones = await _context.Camiones
                .Include(c => c.Conductor)
                .ToListAsync();


            return View(camiones);
        }



        // DETALLE DEL CAMIÓN
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }



            var camion = await _context.Camiones
                .Include(c => c.Conductor)
                .FirstOrDefaultAsync(c => c.IdCamion == id);



            if (camion == null)
            {
                return NotFound();
            }


            return View(camion);
        }
    }
}