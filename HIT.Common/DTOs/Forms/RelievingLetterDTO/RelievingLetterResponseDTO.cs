using System;

namespace HIT.Common.DTOs.Forms.RelievingLetterDTO
{
    public class RelievingLetterResponseDTO
    {
        public int RelievingId { get; set; }

        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string? Department { get; set; }

        public string? Designation { get; set; }

        public DateTime DateOfJoining { get; set; }

        public DateTime LastWorkingDay { get; set; }

        public string? ReasonForLeaving { get; set; }

        public DateTime IssueDate { get; set; }

        public string? TermsAndConditions { get; set; }

        public string? PdfUrl { get; set; }

        public int CompanyId { get; set; }

        public int CreatedBy { get; set; }

        public DateTime CreatedOn { get; set; }
    }
}
