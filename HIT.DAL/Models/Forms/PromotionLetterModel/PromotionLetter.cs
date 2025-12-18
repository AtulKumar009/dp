using System;
using System.ComponentModel.DataAnnotations;

namespace HIT.DAL.Models.Forms.PromotionLetterModel
{
    public class PromotionLetter
    {
        [Key]
        public int PromotionId { get; set; }

        // 👤 Employee Infox
        [Required]
        public int EmployeeId { get; set; }

        [Required, MaxLength(200)]
        public string EmployeeName { get; set; } = null!;

        [Required, MaxLength(200)]
        public string Email { get; set; } = null!;

        [MaxLength(100)]
        public string? Department { get; set; }

        // 🧑‍💼 Designation Info
        [MaxLength(100)]
        public string? CurrentDesignation { get; set; }

        [Required, MaxLength(100)]
        public string NewDesignation { get; set; } = null!;

        // 💰 Salary (Optional but useful)
        public decimal? CurrentSalary { get; set; }

        public decimal? NewSalary { get; set; }

        // 📅 Promotion Info
        [Required]
        public DateTime EffectiveFrom { get; set; }

        public DateTime IssueDate { get; set; } = DateTime.UtcNow;

        // 📝 Letter Content
        public string? Reason { get; set; }

        public string? TermsAndConditions { get; set; }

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
