using CMCS.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMCS.Models
{
    public class Claim
    {
        public int ClaimId { get; set; }

        [Required]
        public int LecturerUserId { get; set; }
        public virtual User? Lecturer { get; set; }

        public int? ProcessedByCoordinatorId { get; set; }
        public virtual User? ProcessedByCoordinator { get; set; }

        public int? ProcessedByManagerId { get; set; }
        public virtual User? ProcessedByManager { get; set; }

        [Required]
        public string Month { get; set; } = string.Empty;

        [Required, Range(2020, 2030)]
        public int Year { get; set; }

        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Required]
        public string Status { get; set; } = "Draft"; // Draft, Submitted, ApprovedByCoordinator, ApprovedByManager, Rejected, Settled

        public string? RejectionReason { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime DateSubmitted { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? DateProcessed { get; set; }

        // Navigation Properties
        public virtual ICollection<ClaimItem> ClaimItems { get; set; } = new List<ClaimItem>();
        public virtual ICollection<SupportingDocument> SupportingDocuments { get; set; } = new List<SupportingDocument>();
    }
}