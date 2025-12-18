using System;

namespace HIT.Common.DTOs.Forms.ExperienceLetterDTO
{
    public class ExperienceLetterResponseDTO
    {
        public int ExperienceLetterId { get; set; }

        // 👤 Employee Info
        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; } = null!;

        public string? Email { get; set; }

        public string? FatherName { get; set; }

        public string? Designation { get; set; }

        public string? Department { get; set; }

        // 📅 Employment Period
        public DateTime DateOfJoining { get; set; }

        public DateTime LastWorkingDay { get; set; }

        // 📝 Letter Content
        public string? Remarks { get; set; }

        public string? ClosingRemarks { get; set; }

        public string? FinalWish { get; set; }

        public DateTime IssueDate { get; set; }

        // 📎 PDF
        public string? PdfUrl { get; set; }

        // 🏢 Tenant / Audit
        public int CompanyId { get; set; }

        public int CreatedBy { get; set; }

        public DateTime CreatedOn { get; set; }

        public string? AuthorizedPersonName { get; set; }
    }
}
