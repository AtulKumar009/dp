using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Policy.Work_Type
{
    public class WorkNatureMasterRequest
    {
        public string WorkNatureName { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }
      
    }
}
