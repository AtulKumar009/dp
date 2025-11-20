using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs
{
    public class ModuleFieldDto
    {
        public int? ModuleId { get; set; }
        public int? SubModuleId { get; set; } // one of these must be present
        public string FieldName { get; set; } = string.Empty;
        public string FieldType { get; set; } = string.Empty;
        public bool IsNullable { get; set; }
        public bool IsPrimaryKey { get; set; }
        public int? MaxLength { get; set; }
        public int? ForeignKeyModuleId { get; set; }
        public int? ForeignKeyFieldId { get; set; }
    }
}
