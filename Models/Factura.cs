using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RegistroFacturas_MVC.Models
{
    public class Factura
    {
        [Key]
        public int FacturaId { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria")]
        [Display(Name = "Fecha")]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "El número de documento es obligatorio")]
        [StringLength(15)]
        [Display(Name = "Documento")]
        public string DocumentoCliente { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombres { get; set; }

        [Required(ErrorMessage = "El apellido es obligatorio")]
        public string Apellidos { get; set; }

        [Required(ErrorMessage = "La dirección es obligatoria")]
        public string Direccion { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [RegularExpression(@"^\d+$", ErrorMessage = "El teléfono solo debe contener números.")]
        public string Telefono { get; set; }

        [Column(TypeName = "money")]
        public decimal ValorBruto { get; set; }

        [Column(TypeName = "money")]
        public decimal Descuento { get; set; }

        [Column(TypeName = "money")]
        public decimal IVA { get; set; }

        [Column(TypeName = "money")]
        public decimal ValorTotal { get; set; }

        public List<FacturaItem> Items { get; set; } = new();
    }
}
