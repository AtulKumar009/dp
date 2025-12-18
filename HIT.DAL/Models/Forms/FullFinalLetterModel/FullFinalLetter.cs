using System;
using System.ComponentModel.DataAnnotations;

namespace HIT.DAL.Models.Forms.FullFinalLetterModel
{
    public class FullFinalLetter
    {
        [Key]
        public int FullFinalId { get; set; }

        // 👤 Employee Info
        [Required]
        public int EmployeeId { get; set; }

        [Required, MaxLength(200)]
        public string EmployeeName { get; set; } = null!;

        [MaxLength(200)]
        public string? Email { get; set; }

        [MaxLength(100)]
        public string? Department { get; set; }

        [MaxLength(100)]
        public string? Designation { get; set; }

        // 📅 Employment Period
        [Required]
        public DateTime DateOfJoining { get; set; }

        [Required]
        public DateTime LastWorkingDay { get; set; }

        // 💰 Settlement Details
        public decimal? GrossSalary { get; set; }
        public decimal? Deductions { get; set; }
        public decimal? NetPayableAmount { get; set; }

        // 📝 Letter Content
        public string? Remarks { get; set; }

        public DateTime IssueDate { get; set; } = DateTime.UtcNow;

        public DateTime? PaymentDate { get; set; }
        // 📎 PDF
        [MaxLength(500)]
        public string? PdfUrl { get; set; }

        // 🏢 Tenant / Audit
        [Required]
        public int CompanyId { get; set; }

        [Required]
        public int CreatedBy { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    }
}
