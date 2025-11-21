using System.ComponentModel.DataAnnotations;
using CMCS.Models;

namespace CMCS.Validations
{
    public class ClaimValidation
    {
        public static ValidationResult ValidateTotalAmount(decimal totalAmount, ValidationContext context)
        {
            if (totalAmount <= 0)
                return new ValidationResult("Total amount must be greater than zero.");

            if (totalAmount > 1000000) // Maximum claim of R1,000,000
                return new ValidationResult("Total amount exceeds maximum allowed limit.");

            return ValidationResult.Success;
        }

        public static ValidationResult ValidateClaimItems(ICollection<ClaimItem> items, ValidationContext context)
        {
            if (items == null || items.Count == 0)
                return new ValidationResult("At least one claim item is required.");

            foreach (var item in items)
            {
                if (item.HoursWorked < 0.1m || item.HoursWorked > 744m)
                    return new ValidationResult($"Hours worked must be between 0.1 and 744 for item: {item.ModuleCode}");

                if (item.HourlyRate < 1m || item.HourlyRate > 1000m)
                    return new ValidationResult($"Hourly rate must be between R1 and R1000 for item: {item.ModuleCode}");
            }

            return ValidationResult.Success;
        }
    }
}
