using System.ComponentModel.DataAnnotations;

namespace CrudEntity.Models
{
    public class Cliente
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [EmailAddress]
        public string Correo { get; set; }

        [Phone]
        public string Telefono { get; set; }
    }
}
