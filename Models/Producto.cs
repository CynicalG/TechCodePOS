using System.ComponentModel.DataAnnotations;

namespace TechCodePOS.Models
{
    public class Producto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; } = string.Empty;

        public string? Marca { get; set; }
        public string? Modelo { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Precio { get; set; }

        [Required]
        public int Stock { get; set; }

        public string? Categoria { get; set; }
        public string? Imagen { get; set; }
    }
}