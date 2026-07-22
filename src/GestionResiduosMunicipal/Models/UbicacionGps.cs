using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionResiduosMunicipal.Models
{
    [Table("ubicaciones_gps")]
    public class UbicacionGps
    {
        [Key]
        [Column("id_gps")]
        public int IdGps { get; set; }


        [Column("id_camion")]
        public int IdCamion { get; set; }


        [Column("latitud")]
        public decimal? Latitud { get; set; }


        [Column("longitud")]
        public decimal? Longitud { get; set; }


        [Column("fecha_hora")]
        public DateTime FechaHora { get; set; } = DateTime.Now;


        // Relación con Camion
        [ForeignKey(nameof(IdCamion))]
        public Camion? Camion { get; set; }
    }
}