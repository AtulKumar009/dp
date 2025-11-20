using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Policy.AttendancePolicyMaster
{
    public class EmployeeAttendancePolicyMapping
    {
        public AttendancePolicyMaster AttendancePolicyMaster;
        public List<int> DepartmentIds;
        public List<int> ShiftIds;
        public List<int> WorkTypeIds;
        public List<int> LocationIds;
        public string EmployeeName { get; set; }
        public string PolicyName { get; set; }

        public int MappingId { get; set; }
        public int EmployeeId { get; set; }
        public int AttendancePolicyId { get; set; }
        public int CompanyId { get; set; }
        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public bool IsActive { get; set; } = true;
        public int? CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    }
}
