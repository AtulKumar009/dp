using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Reports
{
    public class ReportJoin
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }                 // Tenant context
        public int ReportDefinitionId { get; set; }        // FK to parent report
        public string BaseTable { get; set; }              // Primary table in join
        public string JoinTable { get; set; }              // Related/foreign table in join
        public string BaseField { get; set; }              // Field to join on (in base table)
        public string JoinField { get; set; }              // Field to join on (in foreign table)
        public string JoinType { get; set; }               // "INNER", "LEFT", "RIGHT", etc.
        public int JoinOrder { get; set; }                 // For multi-join ordering

        public virtual ReportDefinition ReportDefinition { get; set; }
    }

}
