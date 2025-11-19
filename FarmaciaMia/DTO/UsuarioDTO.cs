namespace FarmaciaMia.DTO
{
    public class UsuarioDTO
    {
        public int IdUsuario { get; set; }
        public string? Correo { get; set; }
        public string Nombre { get; set; } = string.Empty;


        public string Rol { get; set; } = string.Empty;
        public string? Clave_Hash { get; set; }

    }
}
