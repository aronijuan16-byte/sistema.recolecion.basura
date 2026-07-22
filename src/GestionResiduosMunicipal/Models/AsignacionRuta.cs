using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionResiduosMunicipal.Models
{
    [Table("asignaciones_ruta")]
    public class AsignacionRuta
    {
        [Key]
        [Column("id_asignacion")]
        public int IdAsignacion { get; set; }


        [Column("id_camion")]
        public int IdCamion { get; set; }


        [Column("id_ruta")]
        public int IdRuta { get; set; }


        [Column("fecha_asignacion")]
        public DateTime FechaAsignacion { get; set; } = DateTime.Now;


        [Column("estado")]
        [MaxLength(20)]
        public string Estado { get; set; } = "asignada";


        // Relación con Camion
        [ForeignKey(nameof(IdCamion))]
        public Camion? Camion { get; set; }


        // Relación con Ruta
        [ForeignKey(nameof(IdRuta))]
        public Ruta? Ruta { get; set; }
    }
}