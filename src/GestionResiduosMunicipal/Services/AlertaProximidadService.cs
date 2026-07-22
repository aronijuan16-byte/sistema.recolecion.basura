using GestionResiduosMunicipal.Data;
using GestionResiduosMunicipal.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionResiduosMunicipal.Services
{
    public class AlertaProximidadService
    {
        private readonly ApplicationDbContext _context;


        public AlertaProximidadService(ApplicationDbContext context)
        {
            _context = context;
        }



        public async Task GenerarAlertasAsync()
        {

            var ciudadanos = await _context.Ciudadanos
                .Where(c => c.DomicilioLat != null &&
                            c.DomicilioLng != null)
                .ToListAsync();



            var ubicaciones = await _context.UbicacionesGps
                .Include(u => u.Camion)
                .Where(u => u.Latitud != null &&
                            u.Longitud != null)
                .GroupBy(u => u.IdCamion)
                .Select(g => g.OrderByDescending(x => x.FechaHora)
                              .First())
                .ToListAsync();



            foreach (var ciudadano in ciudadanos)
            {

                foreach (var ubicacion in ubicaciones)
                {


                    double distancia = CalcularDistancia(
                        (double)ciudadano.DomicilioLat!,
                        (double)ciudadano.DomicilioLng!,
                        (double)ubicacion.Latitud!,
                        (double)ubicacion.Longitud!
                    );



                    if (distancia <= 500)
                    {


                        bool existe = await _context.Alertas
                            .AnyAsync(a =>
                                a.IdUsuario == ciudadano.IdUsuario &&
                                a.IdCamion == ubicacion.IdCamion &&
                                a.FechaAlerta.Date == DateTime.Today);



                        if (!existe)
                        {

                            var alerta = new Alerta
                            {
                                IdUsuario = ciudadano.IdUsuario,
                                IdCamion = ubicacion.IdCamion,

                                Mensaje =
                                "🚛 El camión recolector está cerca de su domicilio.",

                                DistanciaMetros =
                                (decimal)distancia,

                                FechaAlerta = DateTime.Now,

                                Leida = false
                            };


                            _context.Alertas.Add(alerta);

                        }

                    }

                }

            }



            await _context.SaveChangesAsync();

        }





        private double CalcularDistancia(
            double lat1,
            double lon1,
            double lat2,
            double lon2)
        {


            const double RadioTierra = 6371000;


            double dLat =
                GradosARadianes(lat2 - lat1);


            double dLon =
                GradosARadianes(lon2 - lon1);



            double a =
                Math.Sin(dLat / 2) *
                Math.Sin(dLat / 2)

                +

                Math.Cos(GradosARadianes(lat1)) *
                Math.Cos(GradosARadianes(lat2)) *

                Math.Sin(dLon / 2) *
                Math.Sin(dLon / 2);



            double c =
                2 * Math.Atan2(
                    Math.Sqrt(a),
                    Math.Sqrt(1 - a)
                );



            return RadioTierra * c;

        }





        private double GradosARadianes(double grados)
        {
            return grados * Math.PI / 180;
        }

    }
}