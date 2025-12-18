using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace HIT.Common.DTOs.Forms.LetterOfIntentDTO
{
    public class LetterOfIntentRequestDto
    {
        // Candidate details
        [Required, MaxLength(200)]
        public string CandidateName { get; set; }

        [MaxLength(200)]
        public string? FatherName { get; set; }

        [MaxLength(500)]
        public string? Address { get; set; }

        [EmailAddress, MaxLength(150)]
        public string Email { get; set; }

        [MaxLength(20)]
        public string Phone { get; set; }

        // Job intent
        [Required, MaxLength(100)]
        public string Position { get; set; }

        [MaxLength(100)]
        public string Department { get; set; }

        public DateTime? ProposedJoiningDate { get; set; }

        [MaxLength(100)]
        public string Location { get; set; }

        // Compensation (indicative)
        public decimal? ProposedSalary { get; set; }
        public decimal? Stipend { get; set; }

        [MaxLength(50)]
        public string? Duration { get; set; }
        public IFormFile? File { get; set; } // PDF upload
    }
}
