using FarmaciaMia.DAO;
using FarmaciaMia.DTO;
using FarmaciaMia.Services.Interfaces;

namespace FarmaciaMia.Services
{
    public class ReporteService : IReporteService
    {
        private readonly ReportesDAO _dao;

        public ReporteService(ReportesDAO dao)
        {
            _dao = dao;
        }

        public Task<IEnumerable<ReporteClienteDTO>> ObtenerReporteClientes(DateTime? inicio, DateTime? fin)
            => _dao.ReporteClientesAsync(inicio, fin);
    }
}
