using HIT.DAL.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models
{
    public class Permission :AuditInfo
    {
        public int Id { get; set; }

        // Link to user (Admin)
        public int AdminUserId { get; set; }

        // Foreign key to Module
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

       
    }
}
