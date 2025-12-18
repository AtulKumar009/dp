using HIT.DAL.Models.Base;
using System;
using System.ComponentModel.DataAnnotations;

namespace HIT.DAL.Models.Forms
{
    public class OfferLetter 
    {
        [Key]
        public int OfferId { get; set; }

        [Required]
        [MaxLength(200)]
        public string CandidateName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        [MaxLength(500)]
        public string? Address { get; set; }

        public DateTime? DateOfJoining { get; set; }

        public DateTime IssuedDate { get; set; } = DateTime.UtcNow;

        [Required]
        public int CompanyId { get; set; }

        [MaxLength(100)]
        public string? JobTitle { get; set; }

        [MaxLength(50)]
        public string? EmploymentType { get; set; }

        public decimal? Salary { get; set; }

        [MaxLength(50)]
        public string? Duration { get; set; }

        [MaxLength(100)]
        public string? Department { get; set; }


        public string? CustomFieldsJson { get; set; }

        [MaxLength(500)]
        public string? PdfUrl { get; set; }  // <-- Added this field for the file

        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }
}
