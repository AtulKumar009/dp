namespace HIT.Common.DTOs.Forms.OfferLetterDTO
{
    public class OfferLetterResponseDto
    {
        public int OfferId { get; set; }
        public string CandidateName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string? Address { get; set; }
        public DateTime? DateOfJoining { get; set; }
        public DateTime IssuedDate { get; set; }
        public string? JobTitle { get; set; }
        public string? EmploymentType { get; set; }
        public decimal? Salary { get; set; }
        public string? Duration { get; set; }
        public string? Department { get; set; }
        public string? CustomFieldsJson { get; set; }
        public string? PdfUrl { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }
}

