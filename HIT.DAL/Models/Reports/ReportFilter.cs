using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Reports
{
    public class ReportFilter
    {
        public int Id { get; set; }                        // Unique filter field for the report
        public int CompanyId { get; set; }                 // Tenant context for multi-company setup
        public int ReportDefinitionId { get; set; }        // FK to parent report
        public string FieldName { get; set; }              // DB/model property name
        public string DisplayName { get; set; }            // Friendly name for UI filter selection
        public string Operator { get; set; }               // Operator type (=, BETWEEN, LIKE, etc.)
        public string ValueType { get; set; }              // "Static", "Dynamic", "Parameter", "Range"
        public object Value { get; set; }                  // Default value or UI-supplied filter value
        public bool IsRequired { get; set; }               // Is user forced to specify filter?
        public string ConditionType { get; set; }          // "AND" or "OR" (for compound filters)
        public int FilterOrder { get; set; }               // Display order in filter UI
        public Dictionary<string, object> FilterOptions { get; set; } = new(); // UI config, allowed values, etc.
        public string InputType { get; set; }              // "date", "number", "text" for UI hints
        public object MinValue { get; set; }               // For validating range inputs, e.g. min age
        public object MaxValue { get; set; }               // For validating range inputs, e.g. max age
        public string WarningMessage { get; set; }         // Warn user if input may produce unwanted results

        public virtual ReportDefinition ReportDefinition { get; set; }
    }

}
