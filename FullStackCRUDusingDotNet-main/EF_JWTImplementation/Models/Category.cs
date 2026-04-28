using System.ComponentModel.DataAnnotations;

namespace EF_JWTImplementation.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        // Navigation property — one category has many products
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
