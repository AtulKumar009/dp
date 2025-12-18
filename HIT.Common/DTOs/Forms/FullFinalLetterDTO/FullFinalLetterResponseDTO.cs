using System;

namespace HIT.Common.DTOs.Forms.FullFinalLetterDTO
{
    public class FullFinalLetterResponseDTO
    {
        public int FullFinalId { get; set; }

        // 👤 Employee Info
        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string? Department { get; set; }

        public string? Designation { get; set; }

        // 📅 Employment Dates
        public DateTime DateOfJoining { get; set; }

        public DateTime LastWorkingDay { get; set; }

        // 💰 Settlement Details
        public decimal GrossSalary { get; set; }

        public decimal? Deductions { get; set; }

        public decimal NetPayableAmount { get; set; }

        public DateTime? PaymentDate { get; set; }

        // 📝 Remarks
        public string? Remarks { get; set; }

        public DateTime IssueDate { get; set; }

        // 📎 PDF
        public string? PdfUrl { get; set; }

        // 🏢 Tenant / Audit
        public int CompanyId { get; set; }

        public int CreatedBy { get; set; }

        public DateTime CreatedOn { get; set; }
    }
}
