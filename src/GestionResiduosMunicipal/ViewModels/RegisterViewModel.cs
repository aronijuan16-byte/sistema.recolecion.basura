using System.ComponentModel.DataAnnotations;

namespace GestionResiduosMunicipal.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [Display(Name = "Nombre completo")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "Ingrese un correo válido.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [DataType(DataType.Password)]
        [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirme la contraseña.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Las contraseñas no coinciden.")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Ingrese un teléfono válido.")]
        public string? Telefono { get; set; }

        [Required(ErrorMessage = "Seleccione un tipo de cuenta.")]
        [Display(Name = "Tipo de cuenta")]
        public string Rol { get; set; } = "ciudadano"; // ciudadano | conductor | admin

        // --- Campos específicos de Conductor (opcionales, solo si Rol == conductor) ---
        public string? Licencia { get; set; }
        public string? VehiculoPlaca { get; set; }
        public string? ZonaAsignada { get; set; }

        // --- Campos específicos de Administrador (opcionales, solo si Rol == admin) ---
        public string? Area { get; set; }
    }
}
