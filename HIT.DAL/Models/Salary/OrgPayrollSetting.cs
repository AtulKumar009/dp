using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Salary
{
    public class OrgPayrollSetting
    {
        public int OrgId { get; set; }
        public bool IsFactoryActEnabled { get; set; }
        public decimal OvertimeMultiplier { get; set; } = 2.0M;
        public int FactorType { get; set; } // 1: Fixed30, 2: Fixed26, 3: ActualDays
        public decimal SalaryFactor { get; set; }
    }
}
