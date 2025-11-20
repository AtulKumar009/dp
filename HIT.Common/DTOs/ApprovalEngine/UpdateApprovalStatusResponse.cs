using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.ApprovalEngine
{
    public class UpdateApprovalStatusResponse
    {
        public int ApprovalId { get; set; }
        public int StatusId { get; set; }
        public string StatusName { get; set; }
        public string Message { get; set; }
        public string ApproverName { get; set; }
        public string ActionTaken { get; set; }
    }
}
