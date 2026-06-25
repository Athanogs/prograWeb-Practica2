namespace WEB.Models
{
    public class ConsultaMascotasModel
    {
        public String Cedula { get; set; } = string.Empty;
        public String NombreCliente { get; set; } = string.Empty;
        public String NombreMascota { get; set; } = string.Empty;
        public string Especie { get; set; } = string.Empty;
        public decimal Peso { get; set; }
    }
}
