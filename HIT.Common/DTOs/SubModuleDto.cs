using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs
{
    public class SubModuleDto
    {
        public int SubModuleId { get; set; }
        public int ModuleId { get; set; } // ✅ Add this back
        public string Name { get; set; } = string.Empty;
    }
}
