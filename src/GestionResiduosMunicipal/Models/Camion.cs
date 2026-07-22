using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionResiduosMunicipal.Models
{
    [Table("camiones")]
    public class Camion
    {
        [Key]
        [Column("id_camion")]
        public int IdCamion { get; set; }


        [Column("placa")]
        [Required]
        [MaxLength(10)]
        public string Placa { get; set; } = string.Empty;


        [Column("modelo")]
        [MaxLength(50)]
        public string? Modelo { get; set; }


        [Column("capacidad_kg")]
        public int CapacidadKg { get; set; }


        [Column("estado")]
        [MaxLength(20)]
        public string Estado { get; set; } = "activo";


        [Column("id_conductor")]
        public int? IdConductor { get; set; }


        // Relación con conductor
        [ForeignKey(nameof(IdConductor))]
        public Conductor? Conductor { get; set; }


        // Relaciones futuras
        public ICollection<AsignacionRuta>? AsignacionesRuta { get; set; }

        public ICollection<UbicacionGps>? UbicacionesGps { get; set; }
    }
}