using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models
{
    public class CategoryMaster
    {
       

        public int CategoryId { get; set; }      // Primary Key
        public string CategoryName { get; set; } // e.g., "Factory", "Admin"
        public string? Description { get; set; } // Optional notes
        public bool IsActive { get; set; }

        public int CompanyId { get; set; }


        public int CreatedBy { get; set; }  // User ID of the creator
        public int? UpdatedBy { get; set; } // User ID of the last updater (nullable)
        public DateTime CreatedAt { get; set; }  // Insert timestamp
        public DateTime? UpdatedAt { get; set; } // Update timestamp
    }
}
