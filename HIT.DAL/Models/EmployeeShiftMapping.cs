using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models
{
    public class EmployeeShiftMapping
    {
        public int EmployeeShiftId { get; set; }               // PK
        public int EmployeeId { get; set; }       // FK to Employee
        public int ShiftId { get; set; }          // FK to Shift

        public DateTime EffectiveFrom { get; set; }   // When this shift starts for the employee
        public DateTime? EffectiveTo { get; set; }   // Optional end date (null = ongoing)
        public int CompanyId { get; set; }      // Company context
    }
}
