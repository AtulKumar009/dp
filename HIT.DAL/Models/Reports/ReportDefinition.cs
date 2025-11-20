using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Reports
{
    public class ReportDefinition
    {
        public int Id { get; set; }                     // Unique ID for the report definition
        public int CompanyId { get; set; }              // Links report to a specific company (multi-tenant)
        public string Name { get; set; }                // User-friendly name shown in UI
        public string Description { get; set; }         // Description for documentation/discovery
        public string BaseEntity { get; set; }          // Logical entity (e.g. "Employee"), mapped in backend
        public string BaseTable { get; set; }           // Actual DB table; used for dynamic query building
        public string Category { get; set; }            // Grouping for reports (HR, Payroll, etc.)
        public bool IsActive { get; set; }              // For archiving/soft-deleting reports
        public int CreatedBy { get; set; }              // UserId of creator (for audit/tracking)
        public DateTime CreatedAt { get; set; }         // Timestamp for creation (audit/compliance)
        public int? ModifiedBy { get; set; }            // UserId of last modifier
        public DateTime? ModifiedAt { get; set; }       // Timestamp of last update
        public string OutputType { get; set; }          // Table, Chart, Export, used in frontend
        public Dictionary<string, object> CustomSettings { get; set; } = new(); // Extensible config, e.g. feature flags

        public virtual ICollection<ReportField> ReportFields { get; set; }         // Fields shown/used in report
        public virtual ICollection<ReportFilter> ReportFilters { get; set; }       // Filters available for report
        public virtual ICollection<ReportJoin> ReportJoins { get; set; }           // Joins for multi-table reports
        public virtual ICollection<ReportAggregation> ReportAggregations { get; set; } // Aggregations/groupings
    }

}
