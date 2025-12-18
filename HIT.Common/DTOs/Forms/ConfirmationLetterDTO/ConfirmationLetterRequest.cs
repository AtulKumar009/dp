using Microsoft.AspNetCore.Http;

namespace HIT.BLL.DTOs.Forms
{
    public class ConfirmationLetterRequest
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string? Email { get; set; }
        public string Designation { get; set; }
        public DateTime DateOfJoining { get; set; }
        public DateTime ConfirmationDate { get; set; }
        public string EmploymentType { get; set; }
        public string? Remarks { get; set; }          // Optional
        public string AuthorizedBy { get; set; }

        // File for upload (PDF or other)
        public IFormFile? File { get; set; }
    }
}
