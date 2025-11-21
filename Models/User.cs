using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace CMCS.Models
{
    public class User
    {
        public int UserId { get; set; }

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required]
        public string Email { get; set; } = string.Empty;

        // For simplicity in Phase 2, we'll store a plain text role.
        // In a production system, this would be a more secure enum or separate table.
        [Required]
        public string Role { get; set; } = string.Empty; // "Lecturer", "Coordinator", "Manager"

        // Navigation Properties
        public virtual ICollection<Claim> SubmittedClaims { get; set; } = new List<Claim>();
        public virtual ICollection<Claim> ProcessedByCoordinatorClaims { get; set; } = new List<Claim>();
        public virtual ICollection<Claim> ProcessedByManagerClaims { get; set; } = new List<Claim>();
    }
}
