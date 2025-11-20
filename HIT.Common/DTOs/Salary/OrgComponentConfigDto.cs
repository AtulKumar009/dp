using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Salary
{
    public class OrgComponentConfigDto
    {
        public int ComponentConfigId { get; set; }
        public int OrgId { get; set; }
        public string ComponentName { get; set; }
        public bool IsEnabled { get; set; }
        public int CalculationType { get; set; } // 1: Fixed, 2: Percentage
        public decimal? PercentageValue { get; set; }
        public decimal? FixedAmount { get; set; }
        public int CompanyId { get; set; }
    }
}
