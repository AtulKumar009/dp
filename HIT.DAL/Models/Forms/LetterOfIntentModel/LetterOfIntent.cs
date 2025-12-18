using System.ComponentModel.DataAnnotations;

public class LetterOfIntent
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

    // Compensation (usually indicative)
    public decimal? ProposedSalary { get; set; }
    public decimal? Stipend { get; set; }
    public string? Duration { get; set; } // Internship / Contract duration 
    public int CompanyId { get; set; }
    [MaxLength(500)]
    public string? PdfUrl { get; set; }  // <-- Added this field for the file

    // LOI lifecycle
    public DateTime IssueDate { get; set; }
    public bool IsAccepted { get; set; }
    public DateTime? AcceptedDate { get; set; }
    public int CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public int UpdatedBy { get; set; }
    public DateTime UpdatedOn { get; set; }
}
