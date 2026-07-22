using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionResiduosMunicipal.Models
{
    [Table("conductores")]
    public class Conductor
    {
        [Key]
        [Column("id_conductor")]
        public int IdConductor { get; set; }

        [Column("id_usuario")]
        public int IdUsuario { get; set; }

        [Column("licencia")]
        [Required, MaxLength(20)]
        public string Licencia { get; set; } = string.Empty;

        [Column("vehiculo_placa")]
        [Required, MaxLength(10)]
        public string VehiculoPlaca { get; set; } = string.Empty;

        [Column("disponibilidad")]
        public bool Disponibilidad { get; set; } = true;

        [Column("zona_asignada")]
        [MaxLength(50)]
        public string? ZonaAsignada { get; set; }

        [ForeignKey(nameof(IdUsuario))]
        public Usuario? Usuario { get; set; }
    }
}
