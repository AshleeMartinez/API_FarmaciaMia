namespace FarmaciaMia.Services.Interfaces
{
    public interface IService<T> where T : class
    {
        Task<(bool ok, string error)> CrearAsync(T entity);
        Task<(bool ok, string error)> ActualizarAsync(T entity);
        Task<(bool ok, string error)> EliminarAsync(int id);


        Task<IEnumerable<T>> ListarAsync();
        Task<T?> ObtenerPorIdAsync(int id);
    }
}
