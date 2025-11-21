using System.ComponentModel.DataAnnotations;

namespace CMCS.Models
{
    public class ClaimItem
    {
        public int ClaimItemId { get; set; }
        public int ClaimId { get; set; }
        public virtual Claim? Claim { get; set; }

        [Required(ErrorMessage = "Module code is required")]
        [StringLength(20, ErrorMessage = "Module code cannot exceed 20 characters")]
        public string ModuleCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        [StringLength(255, ErrorMessage = "Description cannot exceed 255 characters")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date of work is required")]
        [DataType(DataType.Date)]
        public DateTime DateOfWork { get; set; }

        [Required(ErrorMessage = "Hours worked is required")]
        [Range(0.1, 744, ErrorMessage = "Hours worked must be between 0.1 and 744 hours")]
        public decimal HoursWorked { get; set; }

        [Required(ErrorMessage = "Hourly rate is required")]
        [Range(1, 1000, ErrorMessage = "Hourly rate must be between R1 and R1000")]
        public decimal HourlyRate { get; set; }

        // FIXED: This is a calculated property - no setter needed
        public decimal LineTotal => HoursWorked * HourlyRate;
    }
}
