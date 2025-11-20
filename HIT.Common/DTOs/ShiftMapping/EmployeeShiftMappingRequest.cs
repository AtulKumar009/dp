using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.ShiftMapping
{
    public class EmployeeShiftMappingRequest
    {
        
        public int EmployeeId { get; set; }       // FK to Employee
        public int ShiftId { get; set; }          // FK to Shift

        public DateTime EffectiveFrom { get; set; }   // When this shift starts for the employee
        public DateTime? EffectiveTo { get; set; }   // Optional end date (null = ongoing)
      
    }
}
