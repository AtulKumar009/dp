using HIT.Common.Enums.Salary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.SalaryCalculation
{
    public class SalaryCalculationRequestDto
    {
        // Which salary calculation type to use
        public SalaryCalculationType CalculationType { get; set; }

        // Month and year for salary calculation
      
    }
}
