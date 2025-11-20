using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace HIT.Common.DTOs.Salary
{
    public class ComponentConfigRequestDto
    {
        [Required]
        public string ComponentName { get; set; } = string.Empty;

        [Required]
        public bool IsEnabled { get; set; }

        [Range(1, 2)]
        public int CalculationType { get; set; } // 1 = Fixed, 2 = Percentage

        [Range(0, 100)]
        public decimal? PercentageValue { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? FixedAmount { get; set; }
    }
}
