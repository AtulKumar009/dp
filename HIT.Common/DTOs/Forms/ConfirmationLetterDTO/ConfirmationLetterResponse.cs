namespace HIT.BLL.DTOs.Forms
{
    public class ConfirmationLetterResponse
    {
        public int ConfirmationId { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string Designation { get; set; }
        public string Department { get; set; }
        public DateTime DateOfJoining { get; set; }
        public DateTime ConfirmationDate { get; set; }
        public string EmploymentType { get; set; }
        public string Remarks { get; set; }
        public DateTime IssuedDate { get; set; }
        public string AuthorizedBy { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
}
