using FarmaciaMia.DAO.Interfaces;
using FarmaciaMia.Data;

namespace FarmaciaMia.DAO
{
    public abstract class RepositoryBase<T> : IRepository<T> where T : class
    {
        protected readonly Conexion _conexion;
        private Conexion conexion;

        protected RepositoryBase(Conexion conexion)
        {
            _conexion = conexion;
        }

        protected RepositoryBase(Conexion conexion)
        {
            this.conexion = conexion;
        }

        //Metodos abstractos
        public abstract Task<IEnumerable<T>> GetAllAsync();
        public abstract Task<T?> GetByIdAsync(int id);
        public abstract Task<int> CreateAsync(T entity);
        public abstract Task<bool> UpdateAsync(T entity);
        public abstract Task<bool> DeleteAsync(int id);

        protected async Task<SqlConnection> GetOpenConnectionAsync()
        {
            var cn = _conexion.ObtenerConexion();
            await cn.OpenAsync();
            return cn;
        }
    }
}
