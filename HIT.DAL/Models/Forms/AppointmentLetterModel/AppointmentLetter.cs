using System;

namespace HIT.DAL.Models.Forms
{
    public class AppointmentLetter
    {
        public int AppointmentId { get; set; }
        public string EmployeeName { get; set; }
        public string? EmployeeEmail { get; set; }

        public string FatherName { get; set; }
        public int DesignationId { get; set; }
        public int DepartmentId { get; set; }
        public DateTime? DateOfJoining { get; set; }
        public DateTime? IssueDate { get; set; }

        // Remove the old Salary string and replace with this:
        public List<SalaryComponent> SalaryComponents { get; set; } = new List<SalaryComponent>();

        public string TermsAndConditions { get; set; }
        public string AuthorizedPersonName { get; set; }
        public string AuthorizedDesignation { get; set; }
        public string DigitalSignatureUrl { get; set; }
        public string CompanyLogoUrl { get; set; }
        public string? OrganizationName { get; set; }
        public string? OrganizationAddress { get; set; }

        public int CompanyId { get; set; }
        public string Email { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

    public class SalaryComponent
    {
        public int SalaryComponentId { get; set; }  // Primary key if using EF
        public string ComponentName { get; set; }
        public string Amount { get; set; }  // Can be decimal if preferred
    }
}
