using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmaciaMia_.Models.DTO
{
    public class MedicamentoCreateDTO
    {
        public int IdMedicamento { get; set; }
        public string? Nombre { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public int Precio { get; set; }
        public int Stock { get; set; }
        public int? ProveedorID { get; set; }
    }
}
