using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionResiduosMunicipal.Models
{
    [Table("rutas")]
    public class Ruta
    {
        [Key]
        [Column("id_ruta")]
        public int IdRuta { get; set; }


        [Column("nombre_ruta")]
        [Required]
        [MaxLength(100)]
        public string NombreRuta { get; set; } = string.Empty;


        [Column("zona")]
        [MaxLength(100)]
        public string? Zona { get; set; }


        [Column("distancia_km")]
        public decimal? DistanciaKm { get; set; }


        [Column("tiempo_estimado")]
        public int? TiempoEstimado { get; set; }


        [Column("estado")]
        [MaxLength(20)]
        public string Estado { get; set; } = "activa";


        // Relación con asignaciones de rutas
        public ICollection<AsignacionRuta>? AsignacionesRuta { get; set; }
    }
}