using GestionResiduosMunicipal.Data;
using GestionResiduosMunicipal.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionResiduosMunicipal.Services
{
    public class OptimizacionRutaService
    {
        private readonly ApplicationDbContext _context;


        public OptimizacionRutaService(ApplicationDbContext context)
        {
            _context = context;
        }



        /// <summary>
        /// Busca la mejor combinación entre camión y ruta activa.
        /// Criterios:
        /// - Camión disponible
        /// - Ruta activa
        /// - Menor distancia de recorrido
        /// </summary>

        public async Task<(Camion? Camion, Ruta? Ruta)> ObtenerRutaOptimizada()
        {

            var camion = await _context.Camiones
                .Where(c => c.Estado == "Disponible")
                .OrderByDescending(c => c.CapacidadKg)
                .FirstOrDefaultAsync();



            var ruta = await _context.Rutas
                .Where(r => r.Estado == "Activo")
                .OrderBy(r => r.DistanciaKm)
                .FirstOrDefaultAsync();



            return (camion, ruta);

        }
    }
}