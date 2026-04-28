using System.ComponentModel.DataAnnotations.Schema;

namespace EF_JWTImplementation.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }      // decimal for accurate currency storage
        public string UserId { get; set; }
        public string? ImageUrl { get; set; }

        // FK to Category — nullable so existing products without a category still work
        public int? CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public Category? Category { get; set; }
    }
}
