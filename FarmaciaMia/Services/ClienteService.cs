using FarmaciaMia.DAO.Interfaces;
using FarmaciaMia.Models;
using FarmaciaMia.Services.Interfaces;

namespace FarmaciaMia.Services
{
    public class ClienteService : ServiceBase<Cliente>, IService<Cliente>
    {
        public ClienteService(IRepository<Cliente> repository) : base(repository) { }
        public override async Task<(bool ok, string error)> CrearAsync(Cliente c)
        {
            // Validacion 1: Campos obligatorios
            if (string.IsNullOrWhiteSpace(c.Nombre) ||
                string.IsNullOrWhiteSpace(c.Telefono))
                return (false, "Los campos Nombre y  Telefono son obligatorios.");

            // Validacion 2: Regla de negocio 
            if (!string.IsNullOrWhiteSpace(c.Correo) && c.Correo.EndsWith("@example.com", StringComparison.OrdinalIgnoreCase))
                return (false, "El dominio de correo 'example.com' no está permitido para el registro.");

            return await CrearAsync(c);
        }

        public override async Task<IEnumerable<Cliente>> ListarAsync() => await base.ListarAsync();
        public override async Task<Cliente?> ObtenerPorIdAsync(int id) => await base.ObtenerPorIdAsync(id);
        public override async Task<(bool ok, string error)> ActualizarAsync(Cliente c) => await base.ActualizarAsync(c);
        public override async Task<(bool ok, string error)> EliminarAsync(int id) => await base.EliminarAsync(id);

    }
}
