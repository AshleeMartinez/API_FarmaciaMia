namespace FarmaciaMia.DTO
{
    public class MedicamentoCreateDTO
    {
        public int IdMedicamento { get; set; }
        public string? Nombre { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public int Precio { get; set; }
        public int Stock { get; set; }
        public int? ProveedorID { get; set; }

    }
}
