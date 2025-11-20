using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Policy.Work_Type
{
    public class CategoryMasterResponse
    {
        public object UpdatedAt;

        public int CategoryId { get; set; }      // Primary Key
        public string CategoryName { get; set; } // e.g., "Factory", "Admin"
        public string? Description { get; set; } // Optional notes
        public bool IsActive { get; set; }


        public int CreatedBy { get; set; }  // User ID of the creator
      
        public DateTime CreatedAt { get; set; }  // Insert timestamp
        public DateTime? ModifiedDate { get; set; } // Update timestamp
        public int CompanyId { get; set; }
        public object UpdatedBy { get; set; }
    }
}
