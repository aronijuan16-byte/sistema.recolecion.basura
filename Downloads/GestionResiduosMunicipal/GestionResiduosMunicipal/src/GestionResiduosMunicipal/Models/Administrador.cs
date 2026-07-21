using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionResiduosMunicipal.Models
{
    [Table("administradores")]
    public class Administrador
    {
        [Key]
        [Column("id_admin")]
        public int IdAdmin { get; set; }

        [Column("id_usuario")]
        public int IdUsuario { get; set; }

        [Column("area")]
        [MaxLength(50)]
        public string? Area { get; set; }

        [Column("nivel_acceso")]
        public int NivelAcceso { get; set; } = 1;

        [ForeignKey(nameof(IdUsuario))]
        public Usuario? Usuario { get; set; }
    }
}
