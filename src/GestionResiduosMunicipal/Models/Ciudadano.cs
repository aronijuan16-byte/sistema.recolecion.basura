using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionResiduosMunicipal.Models
{
    [Table("ciudadanos")]
    public class Ciudadano
    {
        [Key]
        [Column("id_ciudadano")]
        public int IdCiudadano { get; set; }

        [Column("id_usuario")]
        public int IdUsuario { get; set; }

        [Column("domicilio_lat", TypeName = "decimal(10,8)")]
        public decimal? DomicilioLat { get; set; }

        [Column("domicilio_lng", TypeName = "decimal(11,8)")]
        public decimal? DomicilioLng { get; set; }

        [Column("direccion_texto")]
        [MaxLength(200)]
        public string? DireccionTexto { get; set; }

        [Column("verificado")]
        public bool Verificado { get; set; } = false;

        [ForeignKey(nameof(IdUsuario))]
        public Usuario? Usuario { get; set; }
    }
}
