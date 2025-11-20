namespace HIT.Common.DTOs.Forms.OfferLetterDTO
{
    public class OfferLetterRequestDto
    {
        public string CandidateName { get; set; }
        public string Address { get; set; }
        public DateTime DateOfJoining { get; set; }
        public DateTime IssuedDate { get; set; }
        public string JobTitle { get; set; }
        public string EmploymentType { get; set; }
        public decimal? Salary { get; set; }
        public string Duration { get; set; }
        public string Department { get; set; }
        public int TemplateId { get; set; }
        public string CustomFieldsJson { get; set; }
    }
}
