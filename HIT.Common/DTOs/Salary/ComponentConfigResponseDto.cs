using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Salary
{
    public class ComponentConfigResponseDto
    {
        public int ComponentConfigId { get; set; }
        public string ComponentName { get; set; } = string.Empty;
        public bool IsEnabled { get; set; }
        public int CalculationType { get; set; }
        public decimal? PercentageValue { get; set; }
        public decimal? FixedAmount { get; set; }
    }
}
