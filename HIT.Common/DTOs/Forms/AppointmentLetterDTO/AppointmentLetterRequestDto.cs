using HIT.BLL.Services.Forms;
using System;

namespace HIT.Common.DTOs.Forms
{
    public class AppointmentLetterRequestDto
    {
        public string EmployeeName { get; set; }
        public string? EmployeeEmail { get; set; }
        public string FatherName { get; set; }
        public int DesignationId { get; set; }
        public int DepartmentId { get; set; }
        public DateTime DateOfJoining { get; set; }
        public DateTime IssueDate { get; set; }
        public string SalaryComponentsJson { get; set; }
        public string TermsAndConditions { get; set; }
        public int OrganizationAddressId { get; set; }
        // explicitly remove CompanyLogoUrl string – handled by IFormFile now!
    }
}
