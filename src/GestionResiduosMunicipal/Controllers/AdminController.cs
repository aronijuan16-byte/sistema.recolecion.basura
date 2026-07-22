using GestionResiduosMunicipal.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionResiduosMunicipal.Controllers
{
    [Authorize(Roles = "admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;


        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }



        public async Task<IActionResult> Domicilios()
        {

            var ciudadanos = await _context.Ciudadanos
                .Include(c => c.Usuario)
                .Where(c => c.DomicilioLat != null &&
                            c.DomicilioLng != null)
                .ToListAsync();


            return View(ciudadanos);
        }

    }
}