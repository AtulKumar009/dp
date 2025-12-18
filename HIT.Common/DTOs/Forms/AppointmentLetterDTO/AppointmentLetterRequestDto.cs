using HIT.BLL.Services.Forms;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace HIT.Common.DTOs.Forms
{
    public class AppointmentLetterRequestDto
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string? Email { get; set; }
        public string? FatherName { get; set; }

        public int DesignationId { get; set; }
        public int DepartmentId { get; set; }

        public DateTime? DateOfJoining { get; set; }
        public DateTime? IssueDate { get; set; }

        // <-- Change this to a string
        public string? SalaryComponentsJson { get; set; }

        public string TermsAndConditions { get; set; }
        public string AuthorizedPersonName { get; set; }

        public IFormFile? File { get; set; }

        // Helper method to parse JSON string into List<SalaryComponentDto>
        public List<SalaryComponentDto> GetSalaryComponents()
        {
            if (string.IsNullOrEmpty(SalaryComponentsJson))
                return new List<SalaryComponentDto>();

            try
            {
                return JsonSerializer.Deserialize<List<SalaryComponentDto>>(SalaryComponentsJson)!;
            }
            catch
            {
                throw new ArgumentException("SalaryComponentsJson is not a valid JSON array.");
            }
        }
    }
}
