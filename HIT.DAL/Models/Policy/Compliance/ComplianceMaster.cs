using HIT.DAL.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Policy.Compliance
{
    public class ComplianceMaster :AuditInfo
    {
        public int ComplianceId { get; set; }                // Primary Key
        public string ComplianceName { get; set; }           // "Factories Act", "Shops Act", etc.
        public string ComplianceCode { get; set; }           // Unique Code e.g., "FACTORY_ACT"
        public bool IsEnabled { get; set; }                  // ON/OFF Toggle
        public string? Description { get; set; }             // Optional notes
      
        public bool IsDeleted { get; set; }                  // Soft delete
        public string? Status { get; set; }                  // "Active", "Inactive", etc.
        public string? ApplicableStates { get; set; }        // Comma-separated state codes like "MH,DL,KA"
        public int RuleCount { get; set; }                  // Rule summary count (optional)
        public int CompanyId { get; set; }
    }
}
