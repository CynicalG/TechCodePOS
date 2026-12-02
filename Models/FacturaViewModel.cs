namespace TechCodePOS.Models
{
    public class FacturaViewModel
    {
        public int FacturaId { get; set; }
        public string NumeroFactura { get; set; } = "";
        public string MetodoPago { get; set; } = "Efectivo";
        public decimal Subtotal { get; set; }
        public decimal ITBIS { get; set; }
        public decimal Total { get; set; }
        public string NCF { get; set; } = "";
        public List<DetallesItem> Items { get; set; } = new List<DetallesItem>();
    }

    public class DetallesItem
    {
        public string Nombre { get; set; } = "";
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
    }
}
