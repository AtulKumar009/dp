using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Permission
{
    public class PermissionResponse : PermissionRequest
    {
        public int Id { get; set; }

        public int ModuleId { get; set; }

        // Optional: store ModuleName for easier joins (not always necessary)
        public string ModuleName { get; set; }

        // Multi-tenant separation
        public int CompanyId { get; set; }

        // Permission flags
        public bool CanView { get; set; }
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }

        public int? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }= DateTime.Now;
        public int? UpdatedBy { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.Now;



    }
}
