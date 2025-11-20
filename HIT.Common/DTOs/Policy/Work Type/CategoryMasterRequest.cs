using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Policy.Work_Type
{
    public class CategoryMasterRequest
    {
        
        public string CategoryName { get; set; } // e.g., "Factory", "Admin"
        public string? Description { get; set; } // Optional notes
        public bool IsActive { get; set; }


       
    }
}
