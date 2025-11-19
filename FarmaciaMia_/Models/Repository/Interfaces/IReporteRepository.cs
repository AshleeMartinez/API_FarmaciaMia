
using FarmaciaMia_.Models.DTO;

namespace FarmaciaMia_.Models.Repository.Interfaces
{
    public interface IReporteRepository
    {
        Task<IEnumerable<ReporteClienteDTO>> ObtenerReporteClientes(DateTime? inicio, DateTime? fin);
    }
}
