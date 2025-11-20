using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Reports
{
    public class ReportField
    {
        public int Id { get; set; }                        // Unique field entry for this report
        public int CompanyId { get; set; }                 // Links to tenant/company for custom fields
        public int ReportDefinitionId { get; set; }        // FK to parent report
        public string FieldName { get; set; }              // Actual DB/model property used in SQL
        public string DisplayName { get; set; }            // Friendly name for users (UI field picker)
        public string TableName { get; set; }              // DB table; if field is from a related table
        public string DataType { get; set; }               // "String", "Int", "DateTime", etc.
        public bool IsVisible { get; set; }                // Default: is field available for selection?
        public bool IsGroupBy { get; set; }                // Can user group by this field?
        public bool IsAggregate { get; set; }              // Can user aggregate (SUM, COUNT, etc.)?
        public string AggregateFunction { get; set; }      // If aggregate field, which function?
        public int DisplayOrder { get; set; }              // Field ordering in UI/report output
        public bool IsComputed { get; set; }               // Is field a formula/computed column?
        public string ComputedExpression { get; set; }     // Formula or SQL snippet for computed field
        public bool IsMasked { get; set; }                 // Should value be hidden/masked for security?

        public Dictionary<string, object> FieldOptions { get; set; } = new(); // Extensible config (format, permissions, etc.)

        public virtual ReportDefinition ReportDefinition { get; set; }
    }

}
