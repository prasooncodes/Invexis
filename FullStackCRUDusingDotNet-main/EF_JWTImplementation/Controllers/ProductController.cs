using EF_JWTImplementation.DataAccessLayer;
using EF_JWTImplementation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.EntityFrameworkCore;
using EF_JWTImplementation.Dto;
using System.Security.Claims;
using System.Text.Json;

namespace EF_JWTImplementation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly appDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IMemoryCache _cache;

        private const string AllProductsCacheKey = "products_all";
        private string ProductByIdCacheKey(int id) => $"product_{id}";

        // Reads the UserId claim from the JWT token on the current request
        private string? CurrentUserId =>
            User.FindFirstValue("Myapp_User_Id") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

        public ProductController(appDbContext context, IWebHostEnvironment env, IMemoryCache cache)
        {
            _context = context;
            _env = env;
            _cache = cache;
        }

        [HttpGet]
        [EnableRateLimiting("ProductReadPolicy")]
        public IActionResult GetAll()
        {
            if (_cache.TryGetValue(AllProductsCacheKey, out List<Product>? cachedProducts))
                return Ok(cachedProducts);

            var products = _context.products
                .Include(p => p.Category)
                .ToList();

            _cache.Set(AllProductsCacheKey, products, TimeSpan.FromSeconds(60));
            return Ok(products);
        }

        [HttpGet("{id}")]
        [EnableRateLimiting("ProductReadPolicy")]
        public IActionResult GetProductById(int id)
        {
            var cacheKey = ProductByIdCacheKey(id);

            if (_cache.TryGetValue(cacheKey, out Product? cachedProduct))
                return Ok(cachedProduct);

            var product = _context.products
                .Include(p => p.Category)
                .FirstOrDefault(p => p.Id == id);

            if (product == null)
                return NotFound("No such product found");

            _cache.Set(cacheKey, product, TimeSpan.FromSeconds(60));
            return Ok(product);
        }

        [HttpPost]
        [EnableRateLimiting("ProductWritePolicy")]
        public async Task<IActionResult> Insert([FromForm] ProductCreateDto dto)
        {
            if (_env.WebRootPath == null)
                _env.WebRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(dto.Image.FileName)}";
            var folder = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(folder);

            var filePath = Path.Combine(folder, fileName);
            using var stream = new FileStream(filePath, FileMode.Create);
            await dto.Image.CopyToAsync(stream);

            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                UserId = dto.UserId,
                CategoryId = dto.CategoryId,
                ImageUrl = $"uploads/{fileName}"
            };

            _context.products.Add(product);
            await _context.SaveChangesAsync();

            // Write audit log entry
            _context.productAuditLogs.Add(new ProductAuditLog
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Action = AuditAction.Created,
                PerformedByUserId = CurrentUserId,
                NewValues = JsonSerializer.Serialize(new { product.Id, product.Name, product.Price, product.CategoryId })
            });
            await _context.SaveChangesAsync();

            _cache.Remove(AllProductsCacheKey);
            return Ok(product);
        }

        [HttpPut("{id}")]
        [EnableRateLimiting("ProductWritePolicy")]
        public async Task<IActionResult> Update(int id, [FromForm] ProductUpdateDto dto)
        {
            var product = await _context.products.FindAsync(id);
            if (product == null)
                return NotFound("No such product found");

            // Snapshot before update for audit
            var oldSnapshot = JsonSerializer.Serialize(new { product.Id, product.Name, product.Price, product.CategoryId });

            if (dto.Image != null)
            {
                if (!string.IsNullOrEmpty(product.ImageUrl))
                {
                    var oldFilePath = Path.Combine(_env.WebRootPath, product.ImageUrl);
                    if (System.IO.File.Exists(oldFilePath))
                        System.IO.File.Delete(oldFilePath);
                }

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(dto.Image.FileName)}";
                var folder = Path.Combine(_env.WebRootPath, "uploads");
                Directory.CreateDirectory(folder);

                var filePath = Path.Combine(folder, fileName);
                using var stream = new FileStream(filePath, FileMode.Create);
                await dto.Image.CopyToAsync(stream);

                product.ImageUrl = $"uploads/{fileName}";
            }

            product.Name = dto.Name;
            product.Price = dto.Price;
            product.UserId = dto.UserId;
            product.CategoryId = dto.CategoryId;

            await _context.SaveChangesAsync();

            _context.productAuditLogs.Add(new ProductAuditLog
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Action = AuditAction.Updated,
                PerformedByUserId = CurrentUserId,
                OldValues = oldSnapshot,
                NewValues = JsonSerializer.Serialize(new { product.Id, product.Name, product.Price, product.CategoryId })
            });
            await _context.SaveChangesAsync();

            _cache.Remove(ProductByIdCacheKey(id));
            _cache.Remove(AllProductsCacheKey);
            return Ok(product);
        }

        [HttpDelete("{id}")]
        [EnableRateLimiting("ProductWritePolicy")]
        public IActionResult DeleteUser(int id)
        {
            var product = _context.products.Find(id);
            if (product == null)
                return NotFound("No such product found");

            var snapshot = JsonSerializer.Serialize(new { product.Id, product.Name, product.Price, product.CategoryId });

            _context.products.Remove(product);
            _context.SaveChanges();

            // Audit log — product row is gone but the log entry survives
            _context.productAuditLogs.Add(new ProductAuditLog
            {
                ProductId = id,
                ProductName = product.Name,
                Action = AuditAction.Deleted,
                PerformedByUserId = CurrentUserId,
                OldValues = snapshot
            });
            _context.SaveChanges();

            _cache.Remove(ProductByIdCacheKey(id));
            _cache.Remove(AllProductsCacheKey);
            return Ok("Product Deleted");
        }
    }
}
