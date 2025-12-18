using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace HIT.Common.DTOs.Forms.FullFinalLetterDTO
{
    public class FullFinalLetterRequestDTO
    {
        // 👤 Employee Info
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

        // 📅 Employment Dates
        [Required]
        public DateTime DateOfJoining { get; set; }

        [Required]
        public DateTime LastWorkingDay { get; set; }

        // 💰 Settlement Details
        [Required]
        public decimal? GrossSalary { get; set; }

        public decimal? Deductions { get; set; }

        public DateTime? PaymentDate { get; set; }

        // 📝 Remarks
        public string? Remarks { get; set; }

        public DateTime IssueDate { get; set; } = DateTime.UtcNow;

        // 📎 PDF Upload
        public IFormFile? File { get; set; }
    }
}
