using System;

namespace HIT.Common.DTOs.Forms.LetterOfIntentDTO
{
    public class LetterOfIntentResponseDto
    {
        public int LOIId { get; set; }

        // Candidate details
        public string CandidateName { get; set; }
        public string? FatherName { get; set; }
        public string? Address { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        // Job intent
        public string Position { get; set; }
        public string Department { get; set; }
        public DateTime? ProposedJoiningDate { get; set; }
        public string Location { get; set; }

        // Compensation
        public decimal? ProposedSalary { get; set; }
        public decimal? Stipend { get; set; }
        public string? Duration { get; set; }

        // File
        public string? PdfUrl { get; set; }

        // LOI lifecycle
        public DateTime IssueDate { get; set; }
        public bool IsAccepted { get; set; }
        public DateTime? AcceptedDate { get; set; }

        // Audit
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
}
