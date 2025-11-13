using System.ComponentModel.DataAnnotations;

namespace CrudEntity.Models
{
    public class Producto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required]
        [Range(0.01, 10000)]
        public decimal Precio { get; set; }

        [Required]
        [Range(0, 1000)]
        public int Stock { get; set; }
    }
}
