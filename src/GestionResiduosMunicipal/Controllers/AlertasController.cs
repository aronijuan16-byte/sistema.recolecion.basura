using GestionResiduosMunicipal.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionResiduosMunicipal.Controllers
{
    [Authorize(Roles = "admin")]
    public class AlertasController : Controller
    {

        private readonly ApplicationDbContext _context;


        public AlertasController(ApplicationDbContext context)
        {
            _context = context;
        }



        // LISTAR ALERTAS
        public async Task<IActionResult> Index()
        {

            var alertas = await _context.Alertas
                .Include(a => a.Usuario)
                .Include(a => a.Camion)
                .OrderByDescending(a => a.FechaAlerta)
                .ToListAsync();


            return View(alertas);
        }




        // DETALLE DE ALERTA
        public async Task<IActionResult> Details(int? id)
        {

            if (id == null)
            {
                return NotFound();
            }



            var alerta = await _context.Alertas
                .Include(a => a.Usuario)
                .Include(a => a.Camion)
                .FirstOrDefaultAsync(a => a.IdAlerta == id);



            if (alerta == null)
            {
                return NotFound();
            }



            return View(alerta);
        }

    }
}