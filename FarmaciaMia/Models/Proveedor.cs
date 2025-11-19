using System.ComponentModel.DataAnnotations;

namespace FarmaciaMia.Models
{
    public class Proveedor
    {
        public int Id_Proveedor { get; set; }
        [Required, StringLength(50)]
        public string? Nombre { get; set; }
        [Required, StringLength(30)]
        public string? Direccion { get; set; }
        [StringLength(250)]
        public string? Email { get; set; }
        [Required, EmailAddress, StringLength(150)]

        public string? Telefono { get; set; }


    }
}
