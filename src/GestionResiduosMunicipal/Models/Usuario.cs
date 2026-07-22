using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionResiduosMunicipal.Models
{
    [Table("usuarios")]
    public class Usuario
    {
        [Key]
        [Column("id_usuario")]
        public int IdUsuario { get; set; }

        [Column("nombre")]
        [Required, MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Column("email")]
        [Required, MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Column("password_hash")]
        [Required, MaxLength(255)]
        public string PasswordHash { get; set; } = string.Empty;

        // 'ciudadano' | 'conductor' | 'admin'
        [Column("rol")]
        [Required, MaxLength(20)]
        public string Rol { get; set; } = string.Empty;

        [Column("telefono")]
        [MaxLength(15)]
        public string? Telefono { get; set; }

        [Column("fecha_registro")]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        [Column("activo")]
        public bool Activo { get; set; } = true;

        // Navegación 1-a-1 según el rol
        public Ciudadano? Ciudadano { get; set; }
        public Conductor? Conductor { get; set; }
        public Administrador? Administrador { get; set; }
    }
}
