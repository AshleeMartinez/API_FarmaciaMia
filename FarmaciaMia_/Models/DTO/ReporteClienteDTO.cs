using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmaciaMia_.Models.DTO
{
    public class ReporteClienteDTO
    {
        public int IdCliente { get; set; }
        public string Cliente { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public int CantidadPedidos { get; set; }
        public decimal TotalComprado { get; set; }
    }
}
