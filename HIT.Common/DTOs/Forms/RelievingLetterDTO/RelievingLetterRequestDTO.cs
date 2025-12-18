using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace HIT.Common.DTOs.Forms.RelievingLetterDTO
{
    public class RelievingLetterRequestDTO
    {
        [Required]
        public int EmployeeId { get; set; }

        [Required, MaxLength(200)]
        public string EmployeeName { get; set; } = null!;

        [Required, MaxLength(200)]
        public string Email { get; set; } = null!;

        [MaxLength(100)]
        public string? Department { get; set; }

        [MaxLength(100)]
        public string? Designation { get; set; }

        [Required]
        public DateTime DateOfJoining { get; set; }

        [Required]
        public DateTime LastWorkingDay { get; set; }

        public string? ReasonForLeaving { get; set; }
        public DateTime IssueDate { get; set; }

        public string? TermsAndConditions { get; set; }

        // PDF Upload
        public IFormFile? File { get; set; }
    }
}
