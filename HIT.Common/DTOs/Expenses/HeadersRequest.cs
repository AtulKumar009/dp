using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Expenses
{
    public class HeadersRequest
    {
        
        public string HeaderName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? MaxAllowedAmount { get; set; }
        public List<int> AllowedToUserIds { get; set; } // Change from int/nullable/single to List<int>



    }
}
