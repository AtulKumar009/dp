using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Policy.Compliance
{
    public class ComplianceMaster
    {
        public int ComplianceId { get; set; }                // Primary Key
        public string ComplianceName { get; set; }           // "Factories Act", "Shops Act", etc.
        public string ComplianceCode { get; set; }           // Unique Code e.g., "FACTORY_ACT"
        public bool IsEnabled { get; set; }                  // ON/OFF Toggle
        public string? Description { get; set; }             // Optional notes
        public string CreatedBy { get; set; }                // User who created it
        public DateTime CreatedDate { get; set; }            // Creation time
        public string? UpdatedBy { get; set; }               // Last updater
        public DateTime? UpdatedDate { get; set; }           // Last update time
        public bool IsDeleted { get; set; }                  // Soft delete
        public string? Status { get; set; }                  // "Active", "Inactive", etc.
        public string? ApplicableStates { get; set; }        // Comma-separated state codes like "MH,DL,KA"
        public int RuleCount { get; set; }                  // Rule summary count (optional)
    }
}
