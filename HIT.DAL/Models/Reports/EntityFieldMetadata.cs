using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Reports
{
    public class EntityFieldMetadata
    {
        public string FieldName { get; set; }              // DB/model property
        public string DisplayName { get; set; }            // Friendly name
        public string DataType { get; set; }
        public bool IsAggregatable { get; set; }           // For summary/grouping
        public bool IsFilterable { get; set; }             // Can be used as a filter
        public bool IsGroupable { get; set; }              // Can be used for grouping
        public string ComputedExpression { get; set; }     // Formula or SQL for computed fields
        public bool IsMasked { get; set; }                 // Should field be hidden/masked?
    }



}
