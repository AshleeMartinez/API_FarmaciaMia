using FarmaciaMia.DAO.Interfaces;
using FarmaciaMia.Services.Interfaces;

namespace FarmaciaMia.Services
{
    public abstract class ServiceBase<T> : IService<T> where T : class
    {
        protected readonly IRepository<T> _repository;
        protected ServiceBase(IRepository<T> repository)
        {
            _repository = repository;
        }
        public virtual async Task<(bool ok, string error)> ActualizarAsync(T entity)
        {
            var ok = await _repository.UpdateAsync(entity);
            return ok ? (true, string.Empty) : (false, "Error al actualizar el registro");
        }

        public abstract Task<(bool ok, string error)> CrearAsync(T entity);
        public virtual async Task<(bool ok, string error)> EliminarAsync(int id)
        {
            var ok = await _repository.DeleteAsync(id);
            return ok ? (true, string.Empty) : (false, "Error al eliminar el registro");
        }
        public virtual async Task<IEnumerable<T>> ListarAsync()

             => await _repository.GetAllAsync();

        public virtual async Task<T?> ObtenerPorIdAsync(int id)

            => await _repository.GetByIdAsync(id);
    }
}
