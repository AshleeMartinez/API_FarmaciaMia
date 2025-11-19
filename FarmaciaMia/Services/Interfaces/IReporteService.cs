using FarmaciaMia.DTO;

namespace FarmaciaMia.Services.Interfaces
{
    public interface IReporteService
    {
        Task<IEnumerable<ReporteClienteDTO>> ObtenerReporteClientes(DateTime? inicio, DateTime? fin);
    }
}
