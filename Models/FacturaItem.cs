using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace RegistroFacturas_MVC.Models
{
    public class FacturaItem
    {
        [Key]
        public int ItemId { get; set; }

        [Required(ErrorMessage = "El código del artículo es obligatorio")]
        public int CodigoArticulo { get; set; }

        [Required(ErrorMessage = "La cantidad es obligatoria")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que cero.")]
        public int Cantidad { get; set; }

        [Required(ErrorMessage = "El precio unitario es obligatorio")]
        [Range(1, double.MaxValue, ErrorMessage = "El precio unitario debe ser mayor que cero.")]
        [Column(TypeName = "money")]
        public decimal PrecioUnitario { get; set; }

        [Column(TypeName = "money")]
        public decimal Subtotal { get; set; }

        // Clave foránea
        public int FacturaId { get; set; }

        [JsonIgnore] // Evita ciclos y problemas de validación
        public Factura? Factura { get; set; }
    }
}
