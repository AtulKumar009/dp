using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs
{
    public class ModuleDto
    {
        public int ModuleId { get; set; }
        public string Name { get; set; } = string.Empty;

        public List<SubModuleDto>? SubModules { get; set; } // avoid infinite loop
    }
}
