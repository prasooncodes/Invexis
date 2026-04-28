using Microsoft.AspNetCore.Http;

namespace EF_JWTImplementation.Dto
{
    public class ProductCreateDto
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string UserId { get; set; }
        public int? CategoryId { get; set; }
        public IFormFile Image { get; set; }
    }

    public class ProductUpdateDto
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string UserId { get; set; }
        public int? CategoryId { get; set; }
        public IFormFile? Image { get; set; }
    }
}
