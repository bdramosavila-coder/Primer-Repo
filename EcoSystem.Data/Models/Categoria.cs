using System.ComponentModel.DataAnnotations;

namespace EcoSystem.Data.Models
{
    public class Categoria
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        public ICollection<Producto>? Productos { get; set; }
    }
}