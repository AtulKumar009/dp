using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.ApprovalEngine
{
    public class OnDutyWithApprovalResponse
    {
        public int GenericRequestId { get; set; }
        public int ApprovalId { get; set; }
        public DateTime InDateTime { get; set; }
        public DateTime OutDateTime { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string Reason { get; set; }
        public int StatusId { get; set; }
        public string EmployeeName { get; set; }
        public string WorkEmail { get; set; }
        public int ApprovalStatusId { get; set; }
        public string Comments { get; set; }
        public DateTime CreatedOn { get; set; }
        public string ApproverName { get; set; }
        public string ApproverEmail { get; set; }
    }
}
