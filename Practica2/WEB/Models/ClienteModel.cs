namespace WEB.Models
{
    public class ClienteModel
    {
        public long IdCliente { get; set; }
        public String Cedula { get; set; } = string.Empty;
        public String Nombre { get; set; } = string.Empty;
        public String CorreoElectronico { get; set; } = string.Empty;

        public bool Estado { get; set; }

        public List<MascotaModel> Mascotas { get; set; } = new();
    }
}
