using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Reports
{
    public class ReportAggregation
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }                 // Multi-tenant context
        public int ReportDefinitionId { get; set; }        // FK to parent report
        public string FieldName { get; set; }              // Field to aggregate
        public string AggregateFunction { get; set; }      // SUM, COUNT, AVG, etc.
        public string Alias { get; set; }                  // Display name for the summary column
        public int DisplayOrder { get; set; }              // Ordering in summary output

        public virtual ReportDefinition ReportDefinition { get; set; }
    }

}
