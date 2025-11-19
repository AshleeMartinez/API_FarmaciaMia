using FarmaciaMia.Data;
using FarmaciaMia.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace FarmaciaMia.DAO
{
    public class UsuarioDAO
    {
        private readonly Conexion _conexion;

        public UsuarioDAO(Conexion conexion)
        {
            _conexion = conexion;
        }

        public async Task<Usuario?> ValidarUsuarioAsync(string nombre, string contrasena)
        {
            using var cn = _conexion.ObtenerConexion();
            await cn.OpenAsync();

            using var cmd = new SqlCommand(Procedimientos.sp_ValidarUsuario, cn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@Nombre", nombre);
            cmd.Parameters.AddWithValue("@Clave", contrasena);

            using var dr = await cmd.ExecuteReaderAsync();
            if (await dr.ReadAsync())
            {
                return new Usuario
                {
                    Id_Usuario = Convert.ToInt32(dr["IdUsuario"]),
                    Correo = dr["Correo"].ToString()!,
                    Clave_Hash = dr["ClaveHash"].ToString()!,
                    Nombre = dr["Nombre"].ToString()!,
                    Rol = dr["Rol"].ToString()!
                };
            }

            return null;
        }

    }
}
