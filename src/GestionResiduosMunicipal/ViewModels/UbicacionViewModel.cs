using System.ComponentModel.DataAnnotations;

namespace GestionResiduosMunicipal.ViewModels
{
    public class UbicacionViewModel
    {
        [Required]
        [Range(-90, 90, ErrorMessage = "Latitud fuera de rango.")]
        public decimal Lat { get; set; }

        [Required]
        [Range(-180, 180, ErrorMessage = "Longitud fuera de rango.")]
        public decimal Lng { get; set; }

        [MaxLength(200)]
        public string? DireccionTexto { get; set; }
    }
}
