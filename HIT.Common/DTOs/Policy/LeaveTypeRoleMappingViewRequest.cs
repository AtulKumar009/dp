using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Policy
{
    public class LeaveTypeRoleMappingViewRequest
    {
        
        public int LeaveTypeId { get; set; }
        public string LeaveTypeName { get; set; }
       
        public string RoleName { get; set; }
    }
}
