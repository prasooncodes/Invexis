using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EF_JWTImplementation.Models
{
    public enum AuditAction
    {
        Created,
        Updated,
        Deleted
    }

    public class ProductAuditLog
    {
        public int Id { get; set; }

        // Which product was affected (kept even after product deletion)
        public int ProductId { get; set; }

        [StringLength(200)]
        public string ProductName { get; set; }   // snapshot at time of action

        public AuditAction Action { get; set; }

        // Who performed the action
        [StringLength(450)]
        public string? PerformedByUserId { get; set; }

        public DateTime PerformedAt { get; set; } = DateTime.UtcNow;

        // JSON snapshot of the product state before the change (null for Created)
        public string? OldValues { get; set; }

        // JSON snapshot of the product state after the change (null for Deleted)
        public string? NewValues { get; set; }

        // Navigation property — nullable FK so logs survive user deletion
        [ForeignKey(nameof(PerformedByUserId))]
        public User? PerformedBy { get; set; }
    }
}
