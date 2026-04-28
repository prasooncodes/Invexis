using EF_JWTImplementation.DataAccessLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace EF_JWTImplementation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuditLogController : ControllerBase
    {
        private readonly appDbContext _context;

        public AuditLogController(appDbContext context)
        {
            _context = context;
        }

        // GET api/AuditLog — full log, newest first
        [HttpGet]
        [EnableRateLimiting("ProductReadPolicy")]
        public async Task<IActionResult> GetAll()
        {
            var logs = await _context.productAuditLogs
                .Include(a => a.PerformedBy)
                .OrderByDescending(a => a.PerformedAt)
                .Select(a => new
                {
                    a.Id,
                    a.ProductId,
                    a.ProductName,
                    Action = a.Action.ToString(),
                    PerformedBy = a.PerformedBy != null ? a.PerformedBy.Username : "system",
                    a.PerformedAt,
                    a.OldValues,
                    a.NewValues
                })
                .ToListAsync();

            return Ok(logs);
        }

        // GET api/AuditLog/product/5 — history for a specific product
        [HttpGet("product/{productId}")]
        [EnableRateLimiting("ProductReadPolicy")]
        public async Task<IActionResult> GetByProduct(int productId)
        {
            var logs = await _context.productAuditLogs
                .Where(a => a.ProductId == productId)
                .OrderByDescending(a => a.PerformedAt)
                .Select(a => new
                {
                    a.Id,
                    Action = a.Action.ToString(),
                    PerformedBy = a.PerformedBy != null ? a.PerformedBy.Username : "system",
                    a.PerformedAt,
                    a.OldValues,
                    a.NewValues
                })
                .ToListAsync();

            return Ok(logs);
        }
    }
}
