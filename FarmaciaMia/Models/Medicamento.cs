using System.ComponentModel.DataAnnotations;

namespace FarmaciaMia.Models
{
    public class Medicamento
    {
        public int Id_Medicamento { get; set; }
        [Required, StringLength(50)]
        public string Nombre { get; set; } = string.Empty;
        [Required]
        [StringLength(30)]
        public string Descripcion { get; set; } = string.Empty;
        [Required]
        [StringLength(500)]
        public decimal Precio { get; set; } = decimal.Zero;
        public int Stock { get; set; }
        [Required]

        public Proveedor proveedor { get; set; }

    }
}
