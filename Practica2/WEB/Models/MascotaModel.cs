namespace WEB.Models
{
    public class MascotaModel
    {
        public long IdMascota { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Especie { get; set; } = string.Empty;

        public string Raza { get; set; } = string.Empty;

        public decimal Peso { get; set; }

        public long IdCliente { get; set; }

    }
}
