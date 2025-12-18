using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Employee
{
    public class EmployeeResponse
    {

        public int Id { get; set; }
        public string EmployeeCode { get; set; }
        public string FullName { get; set; }
        public DateTime DateOfJoining { get; set; }
        public string WorkEmail { get; set; }
        public string MobileNumber { get; set; }
        public bool IsDirector { get; set; }
        public string Gender { get; set; }
        public int DepartmentId { get; set; }
        public int DesignationId { get; set; }
        public int WorkLocationId { get; set; }
        public int PayScheduleId { get; set; }
        public int CompanyId { get; set; }

        public bool PortalAccessEnabled { get; set; }
        public string? AadhaarCardNumber { get; set; }

        public string? ProfileImageUrl { get; set; }

    }
}
