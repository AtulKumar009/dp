using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace HIT.Common.DTOs.Forms.IncrementLetterDTO
{
    public class IncrementLetterRequestDTO
    {
        [Required]
        public int EmployeeId { get; set; }

        [Required, MaxLength(200)]
        public string EmployeeName { get; set; } = null!;

        [Required, MaxLength(200)]
        public string Email { get; set; }

        [MaxLength(100)]
        public string? Designation { get; set; }

        [MaxLength(100)]
        public string? Department { get; set; }

        [Required]
        public decimal CurrentSalary { get; set; }

        [Required]
        public decimal IncrementAmount { get; set; }

        [Required]
        public DateTime EffectiveFrom { get; set; }

        public DateTime IssueDate { get; set; } = DateTime.UtcNow;

        public string? Reason { get; set; }

        public string? TermsAndConditions { get; set; }

        // 📎 PDF File
        public IFormFile? File { get; set; }
    }
}
