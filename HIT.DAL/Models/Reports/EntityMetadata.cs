using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Reports
{
    public class EntityMetadata
    {
        public string EntityName { get; set; }             // Logical business module (e.g. "Employee")
        public string TableName { get; set; }              // Actual DB table for mapping
        public IList<EntityFieldMetadata> Fields { get; set; }
    }


}
