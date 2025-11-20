namespace HIT.BLL.DTOs.Forms
{
    public class ConfirmationLetterRequest
    {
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
    }
}
