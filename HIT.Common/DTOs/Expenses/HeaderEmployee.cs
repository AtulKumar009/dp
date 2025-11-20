using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Expenses
{
    public class HeaderEmployee
    {
        public int HeaderId { get; set; }
        public string HeaderName { get; set; } = string.Empty;
        public string? MaxAllowedAmount { get; set; }

    }
}
