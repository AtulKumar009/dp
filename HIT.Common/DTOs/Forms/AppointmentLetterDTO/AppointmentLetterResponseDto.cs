using HIT.BLL.Services.Forms;
using HIT.DAL.Models.Forms;
using System;

namespace HIT.Common.DTOs.Forms
{
    public class AppointmentLetterResponseDto
    {
        public int AppointmentId { get; set; }
        public string EmployeeName { get; set; }
        public string? EmployeeEmail { get; set; }

        public string FatherName { get; set; }
        public int Designation { get; set; }
        public int Department { get; set; }
        public DateTime DateOfJoining { get; set; }
        public DateTime IssueDate { get; set; }
        public List<SalaryComponentDto> SalaryComponents { get; set; }
        public string TermsAndConditions { get; set; }
        public string DigitalSignatureUrl { get; set; }
        public string CompanyLogoUrl { get; set; }
        public int CompanyId { get; set; }
        public string Email { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }

        // Additional organization details for UI display
        public string OrganizationName { get; set; }
        public string OrganizationAddress { get; set; }
        public string AuthorizedPersonName { get; set; }
        public string AuthorizedPersonDesignation { get; set; }
        public string AuthorizedPersonEmail { get; set; }
    }
}
