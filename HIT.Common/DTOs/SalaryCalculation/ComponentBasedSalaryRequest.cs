using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.SalaryCalculation
{
    public class ComponentBasedSalaryRequest
    {
        // Components HR wants to calculate based on attendance
        public Dictionary<string, decimal> SelectedComponents { get; set; }

        // Components to remain as-is (not adjusted by attendance)
        public Dictionary<string, decimal> OtherComponents { get; set; }
    }
}
