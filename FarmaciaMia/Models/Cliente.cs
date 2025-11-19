using System.ComponentModel.DataAnnotations;

namespace FarmaciaMia.Models
{
    public class Cliente
    {
        public int Id_Cliente { get; set; }
        [Required, StringLength(50)]
        public string? Nombre { get; set; } = string.Empty;
        [StringLength(30)]
        public string Correo { get; set; } = string.Empty;
        [Required, EmailAddress, StringLength(100)]
        public string? Direccion { get; set; } = string.Empty;
        [StringLength(250)]
        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
        public string? Telefono { get; set; }
    }
}
