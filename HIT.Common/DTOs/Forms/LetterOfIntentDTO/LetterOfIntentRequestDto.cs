namespace HIT.Common.DTOs.Forms.LetterOfIntentDTO
{
    public class LetterOfIntentRequestDto
    {
        public string CandidateName { get; set; }
        public string FatherName { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        public string Position { get; set; }
        public string Department { get; set; }
        public DateTime DateOfJoining { get; set; }
        public string Location { get; set; }

        public decimal Stipend { get; set; }
        public decimal Salary { get; set; }
        public string Duration { get; set; }

        public string CompanyName { get; set; }
        public string CompanyAddress { get; set; }

        public string TermsAndConditions { get; set; }
        public string AuthorizedSignatory { get; set; }
    }
}
