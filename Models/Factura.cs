namespace TechCodePOS.Models
{
    public class Factura
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }

        public ICollection<DetalleFactura> Detalles { get; set; }
    }
}

