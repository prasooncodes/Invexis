using EF_JWTImplementation.DataAccessLayer;
using EF_JWTImplementation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Caching.Memory;

namespace EF_JWTImplementation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly appDbContext _context;
        private readonly IMemoryCache _cache;
        private const string CacheKey = "categories_all";

        public CategoryController(appDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        [HttpGet]
        [EnableRateLimiting("ProductReadPolicy")]
        public IActionResult GetAll()
        {
            if (_cache.TryGetValue(CacheKey, out List<Category>? cached))
                return Ok(cached);

            var categories = _context.categories.ToList();
            _cache.Set(CacheKey, categories, TimeSpan.FromMinutes(10)); // categories change rarely
            return Ok(categories);
        }

        [HttpGet("{id}")]
        [EnableRateLimiting("ProductReadPolicy")]
        public IActionResult GetById(int id)
        {
            var category = _context.categories.Find(id);
            if (category == null)
                return NotFound("Category not found");
            return Ok(category);
        }

        [HttpPost]
        [EnableRateLimiting("ProductWritePolicy")]
        public IActionResult Create([FromBody] Category category)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.categories.Add(category);
            _context.SaveChanges();
            _cache.Remove(CacheKey);
            return Ok(category);
        }

        [HttpPut("{id}")]
        [EnableRateLimiting("ProductWritePolicy")]
        public IActionResult Update(int id, [FromBody] Category updated)
        {
            var category = _context.categories.Find(id);
            if (category == null)
                return NotFound("Category not found");

            category.Name = updated.Name;
            category.Description = updated.Description;
            _context.SaveChanges();
            _cache.Remove(CacheKey);
            return Ok(category);
        }

        [HttpDelete("{id}")]
        [EnableRateLimiting("ProductWritePolicy")]
        public IActionResult Delete(int id)
        {
            var category = _context.categories.Find(id);
            if (category == null)
                return NotFound("Category not found");

            _context.categories.Remove(category);
            _context.SaveChanges();
            _cache.Remove(CacheKey);
            return Ok("Category deleted");
        }
    }
}
