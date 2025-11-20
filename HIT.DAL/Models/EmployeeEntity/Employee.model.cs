using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.EmployeeEntity
{
    public class Employee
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
        public int OrgId { get; set; }
        public bool PortalAccessEnabled { get; set; }
        public EmployeePersonalDetails? PersonalDetails { get; set; }
        public int CompanyId { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? AadhaarCardNumber { get; set; }

    }
}
