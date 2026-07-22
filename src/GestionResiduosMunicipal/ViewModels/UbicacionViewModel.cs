using System.ComponentModel.DataAnnotations;

namespace GestionResiduosMunicipal.ViewModels
{
    public class UbicacionViewModel
    {

        [Required(ErrorMessage = "La latitud es obligatoria")]
        public decimal Lat { get; set; }


        [Required(ErrorMessage = "La longitud es obligatoria")]
        public decimal Lng { get; set; }


        [MaxLength(200)]
        public string? DireccionTexto { get; set; }

    }
}