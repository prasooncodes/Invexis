using EF_JWTImplementation.DataAccessLayer;
using EF_JWTImplementation.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EF_JWTImplementation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous] // Crucial so Angular can fetch the list for the login check
    public class UserRoleController : ControllerBase
    {
        private readonly appDbContext _context;

        public UserRoleController(appDbContext context)
        {
            _context = context;
        }

        // GET: api/UserRole
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetAllUsers()
        {
            // Returns all users with their Username and Password fields
            return await _context.users.ToListAsync();
        }

        // POST: api/UserRole (Register/Create)
        [HttpPost]
        public async Task<ActionResult<User>> CreateUser([FromBody] User user)
        {
            _context.users.Add(user);
            await _context.SaveChangesAsync();
            return Ok(user);
        }

        // DELETE: api/UserRole/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            // Use FirstOrDefault if 'id' is your key; adjust property name if it's different
            var user = await _context.users.FirstOrDefaultAsync(u => u.Username == id.ToString());
            if (user == null) return NotFound();

            _context.users.Remove(user);
            await _context.SaveChangesAsync();
            return Ok(new { message = "User deleted" });
        }
    }
}
