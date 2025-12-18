using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace HIT.Common.DTOs.Forms.PromotionLetterDTO
{
    public class PromotionLetterRequestDTO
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
        public string? CurrentDesignation { get; set; }

        [Required, MaxLength(100)]
        public string NewDesignation { get; set; } = null!;

        public decimal? CurrentSalary { get; set; }

        public decimal? NewSalary { get; set; }

        [Required]
        public DateTime EffectiveFrom { get; set; }

        public DateTime IssueDate { get; set; } = DateTime.UtcNow;

        public string? Reason { get; set; }

        public string? TermsAndConditions { get; set; }

        // 📎 PDF Upload
        public IFormFile? File { get; set; }
    }
}
