using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Expenses
{
    public class Headers
    {
        public int HeaderId { get; set; }
        public string HeaderName { get; set; } = string.Empty;
        public string? MaxAllowedAmount {  get; set; }
        public List<int> AllowedToUserIds { get; set; } = new List<int>();
        public string Description { get; set; } = string.Empty;
        public int CompanyId { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
    }
}
