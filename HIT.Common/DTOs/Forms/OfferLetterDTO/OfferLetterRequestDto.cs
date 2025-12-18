using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace HIT.Common.DTOs.Forms.OfferLetterDTO
{
    public class OfferLetterRequestDto
    {
        [Required]
        [MaxLength(200)]
        public string CandidateName { get; set; }

        public string Email { get; set; }

        [MaxLength(20)]
        public string Phone { get; set; }

        [MaxLength(500)]
        public string? Address { get; set; }

        public DateTime? DateOfJoining { get; set; }

        public DateTime IssuedDate { get; set; } = DateTime.UtcNow;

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

        public IFormFile? File { get; set; } // PDF upload
    }
}
