using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EF_JWTImplementation.Models
{
    public class RefreshToken
    {
        public int Id { get; set; }

        [Required]
        [StringLength(450)]
        public string UserId { get; set; }

        [Required]
        public string Token { get; set; }           // cryptographically random value

        public DateTime ExpiresAt { get; set; }     // e.g. 7 days from issue

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsRevoked { get; set; } = false;

        public DateTime? RevokedAt { get; set; }

        // Which JWT access token this refresh token was issued alongside
        [StringLength(500)]
        public string? JwtId { get; set; }

        // Navigation property
        [ForeignKey(nameof(UserId))]
        public User User { get; set; }
    }
}
