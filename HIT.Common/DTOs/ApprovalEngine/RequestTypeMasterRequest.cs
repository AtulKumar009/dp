using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.ApprovalMaster
{
    public class RequestTypeMasterRequest
    {
       
        public string RequestTypeName { get; set; } = null!;
        public string? RequestTypeCode { get; set; }
     
    }
}
