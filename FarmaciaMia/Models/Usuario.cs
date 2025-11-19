using System.ComponentModel.DataAnnotations;

namespace FarmaciaMia.Models
{
    public class Usuario
    {
        public int Id_Usuario { get; set; }
        [Required, StringLength(50)]

        public string Nombre { get; set; } = string.Empty;
        [Required, StringLength(50)]

        public string Rol { get; set; } = string.Empty;
        public string? Correo { get; set; }
        [Required, EmailAddress, StringLength(100)]
        public string Clave_Hash { get; set; } = string.Empty;


    }
}
