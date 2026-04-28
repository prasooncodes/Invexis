using System.ComponentModel.DataAnnotations;

namespace EF_JWTImplementation.Models
{
    public class Role
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }   // e.g. "Admin", "User", "Manager"

        [StringLength(200)]
        public string? Description { get; set; }

        // Navigation property
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }
}
