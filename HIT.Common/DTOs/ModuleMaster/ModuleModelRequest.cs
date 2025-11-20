using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.ModuleMaster
{
    public class ModuleModelRequest
    {
        public string ModuleName { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; } = true;
      
       
      
    }
}
