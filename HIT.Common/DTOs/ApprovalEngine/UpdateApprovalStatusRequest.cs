using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.ApprovalEngine
{
    public class UpdateApprovalStatusRequest
    {
        public int StatusId { get; set; }
        public string? Comments { get; set; }
    }
}
