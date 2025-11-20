using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.EmployeeEntity
{
    public class WeekendPolicyMapping
    {
        public int MappingId { get; set; }

        public int WeekendPolicyId { get; set; }
        public int? DepartmentId { get; set; }
        public int? LocationId { get; set; }
        public int? EmployeeId { get; set; }

        public bool IsDefault { get; set; }

        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
    }
}
