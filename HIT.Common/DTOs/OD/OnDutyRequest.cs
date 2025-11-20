using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.OD
{
    public class OnDutyRequest
    {

        public DateTime InDateTime { get; set; }
        public DateTime OutDateTime { get; set; }

    

        public string Reason { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public List<int>? CustomApproverIds { get; set; }



    }
}
