using HIT.Common.Enums.Salary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.SalaryStruct
{
    public class EnabledSalaryCalculationInfo
    {
        public SalaryCalculationType CalculationType { get; set; }

        // Only one of these will be populated depending on the type
        public AttendanceSalaryRuleResponse? AttendanceConfig { get; set; }
        public DynamicComponentSalaryRuleResponse? DynamicComponentConfig { get; set; }
    }
}
