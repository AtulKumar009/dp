using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Attendance
{
    public class WeekendPolicyMappingResponse
    {
        public int MappingId { get; set; }

        public int WeekendPolicyId { get; set; }
        public string WeekendPolicyName { get; set; }

        public int? DepartmentId { get; set; }
        public string DepartmentName { get; set; }

        public int? LocationId { get; set; }
        public string LocationName { get; set; }

        public int? EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }

        public bool IsDefault { get; set; }

        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
    }
}
