using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Employee
{
    public class EmployeeExportDto
    {
        public string EmployeeCode { get; set; }
        public string FullName { get; set; }
        public DateTime DateOfJoining { get; set; }
        public string WorkEmail { get; set; }
        public string MobileNumber { get; set; }
        public bool IsDirector { get; set; }
        public string Gender { get; set; }
        public string DepartmentName { get; set; }
        public string DesignationTitle { get; set; }
        public string WorkLocationName { get; set; }
        public string CompanyName { get; set; }
        public bool PortalAccessEnabled { get; set; }
      
        public string PayScheduleName { get; set; }
        public string? AdhaarCardNumber { get; set; }

    }
}
