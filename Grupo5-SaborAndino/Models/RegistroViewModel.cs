using System.ComponentModel.DataAnnotations;

namespace Grupo5_SaborAndino.Models
{
    public class RegistroViewModel
    {
        [Required(ErrorMessage = "Ingrese sus nombres"), StringLength(80)]
        public string Nombres { get; set; } = "";

        [Required(ErrorMessage = "Ingrese sus apellidos"), StringLength(80)]
        public string Apellidos { get; set; } = "";

        [Required(ErrorMessage = "Ingrese su correo"), EmailAddress(ErrorMessage = "Correo no válido"), StringLength(100)]
        public string Correo { get; set; } = "";

        [StringLength(15)]
        public string? Telefono { get; set; }


        [Required(ErrorMessage = "Ingrese una contraseña"), StringLength(100, MinimumLength = 6, ErrorMessage = "Mínimo 6 caracteres")]
        [DataType(DataType.Password)]
        public string Clave { get; set; } = "";

        [Required(ErrorMessage = "Confirme la contraseña"), Compare(nameof(Clave), ErrorMessage = "Las contraseñas no coinciden")]
        [DataType(DataType.Password)]
        public string ConfirmarClave { get; set; } = "";
    }
}
