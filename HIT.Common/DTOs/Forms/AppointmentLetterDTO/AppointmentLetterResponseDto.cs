using HIT.BLL.Services.Forms;
using System;
using System.Collections.Generic;

namespace HIT.Common.DTOs.Forms
{
    public class AppointmentLetterResponseDto
    {
        public int AppointmentId { get; set; }

        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string? Email { get; set; }
        public string? FatherName { get; set; }

        public int DesignationId { get; set; }
        public int DepartmentId { get; set; }

        public DateTime? DateOfJoining { get; set; }
        public DateTime? IssueDate { get; set; }

        public List<SalaryComponentDto> SalaryComponents { get; set; }

        public string TermsAndConditions { get; set; }
        public string AuthorizedPersonName { get; set; }

        public string? PdfUrl { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
