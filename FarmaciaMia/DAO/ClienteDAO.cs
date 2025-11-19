using FarmaciaMia.DAO.Interfaces;
using System.Data;
using Microsoft.Data.SqlClient;
using FarmaciaMia.Data;
using FarmaciaMia.Models;


namespace FarmaciaMia.DAO
{
    public class ClienteDAO : RepositoryBase<Cliente>, IRepository<Cliente>
    {
        public ClienteDAO(Conexion conexion) : base(conexion) { }

        public override async Task<IEnumerable<Cliente>> GetAllAsync()
        {
            var listas = new List<Cliente>();// Lista para almacenar los clientes

            using var cn = await GetOpenConnectionAsync();
            using var cmd = new SqlCommand(Procedimientos.sp_Listar_Cliente, cn)
            {
                CommandType = CommandType.StoredProcedure
            };
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var cliente = new Cliente
                {
                    Id_Cliente = Convert.ToInt32(reader["IdCliente"]),
                    Nombre = reader["Nombre"].ToString() ?? "",
                    Direccion = reader["Direccion"].ToString() ?? "",
                    Telefono = reader["Telefono"] == DBNull.Value ? null : reader["telefono"].ToString()
                };
                if (reader.GetSchemaTable()?.Columns.Contains("fecha_registro") == true && reader["fecha_registro"] != DBNull.Value)

                    cliente.FechaRegistro = Convert.ToDateTime(reader["fecha_registro"]);
                listas.Add(cliente);

            }
            return listas;
        }

        public override async Task<Cliente?> GetByIdAsync(int id)
        {
            using var cn = await GetOpenConnectionAsync();
            using var cmd = new SqlCommand(Procedimientos.sp_Obtener_Cliente_Por_ID, cn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@IdCliente", id);
            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                var cliente = new Cliente
                {
                    Id_Cliente = Convert.ToInt32(reader["IdCliente"]),
                    Nombre = reader["Nombre"].ToString() ?? "",
                    Direccion = reader["Direccion"].ToString() ?? "",
                    Telefono = reader["Telefono"] == DBNull.Value ? null : reader["Telefono"].ToString(),
                    FechaRegistro = Convert.ToDateTime(reader["FechaRegistro"])
                };
                if (reader.GetSchemaTable()?.Columns.Contains("fecha_registro") == true && reader["fecha_registro"] != DBNull.Value)
                    cliente.FechaRegistro = Convert.ToDateTime(reader["fecha_registro"]);
                return cliente;

            }
            return null; // Cliente no encontrado
        }

        public override async Task<int> CreateAsync(Cliente c)
        {
            using var cn = await GetOpenConnectionAsync();
            using var cmd = new SqlCommand(Procedimientos.sp_Insertar_Cliente, cn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@Nombre", c.Nombre);
            cmd.Parameters.AddWithValue("@Direccion", c.Direccion);

            cmd.Parameters.AddWithValue("@Fecha_Registro", c.FechaRegistro);
            cmd.Parameters.AddWithValue("@Telefono", (object?)c.Telefono ?? DBNull.Value);

            var result = await cmd.ExecuteScalarAsync();
            if (result != null)
            {
                c.Id_Cliente = Convert.ToInt32(result);
                return c.Id_Cliente;
            }
            return 0;
        }

        public override async Task<bool> UpdateAsync(Cliente c)
        {
            using var cn = await GetOpenConnectionAsync();
            using var cmd = new SqlCommand(Procedimientos.sp_Actualizar_Cliente, cn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@IdCliente", c.Id_Cliente);
            cmd.Parameters.AddWithValue("@Nombre", c.Nombre);

            cmd.Parameters.AddWithValue("@Direccion", c.Direccion);

            cmd.Parameters.AddWithValue("@Fecha_Registro", c.FechaRegistro);
            cmd.Parameters.AddWithValue("@Telefono", (object?)c.Telefono ?? DBNull.Value);
            var result = await cmd.ExecuteScalarAsync();
            return result != null && Convert.ToInt32(result) == 1;
        }

        public override async Task<bool> DeleteAsync(int id)
        {
            using var cn = await GetOpenConnectionAsync();
            using var cmd = new SqlCommand(Procedimientos.sp_Eliminar_Cliente, cn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@IdCliente", id);
            var result = await cmd.ExecuteScalarAsync();
            return result != null && Convert.ToInt32(result) == 1;
        }
    }
}
