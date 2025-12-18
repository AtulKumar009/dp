using HIT.DAL.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.EmployeeEntity
{
    public class EmployeeImage : AuditInfo
    {
        public int EmployeeImageId { get; set; }
        public int EmployeeId { get; set; }
         public int CompanyId { get; set; }

        // CDN / Blob / Local path
        public string ImageUrl { get; set; } = string.Empty;

        // Profile, Aadhaar, PAN, IDCard, Signature
        public string ImageCategory { get; set; } = "Profile";

        // Only one active profile image
        public bool IsActive { get; set; } = true;
    }

}
