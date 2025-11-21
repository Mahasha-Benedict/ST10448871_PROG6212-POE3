using CMCS.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMCS.Models
{
    public class SupportingDocument
    {
        public int DocumentId { get; set; }

        [Required]
        public int ClaimId { get; set; }
        public virtual Claim? Claim { get; set; }

        [Required]
        public string OriginalFileName { get; set; } = string.Empty;

        [Required]
        public string StoredFileName { get; set; } = string.Empty; // Unique name for secure storage

        [Required]
        public string FileType { get; set; } = string.Empty;

        [DataType(DataType.DateTime)]
        public DateTime UploadDate { get; set; } = DateTime.Now;

        // This is not stored in the DB, it's for the file upload form
        [NotMapped]
        public IFormFile? File { get; set; }
    }
}
