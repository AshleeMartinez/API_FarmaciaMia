namespace FarmaciaMia.DTO
{
    public class ClienteCreateDTO
    {
        public int IdCliente { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Direccion { get; set; }
        = string.Empty;

        public string? Telefono { get; set; }
    }
}
