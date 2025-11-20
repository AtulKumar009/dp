using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.OD
{
    public class OnDutyResponse
    {
        public int OnDutyID { get; set; }

        public DateTime InDateTime { get; set; }
        public DateTime OutDateTime { get; set; }
        public int TotalTime
        {
            get
            {
                if (OutDateTime > InDateTime)
                    return (int)(OutDateTime - InDateTime).TotalMinutes;
                return 0;
            }
        }

        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        public string Reason { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int StatusId { get; set; }
        public string AppliedBy { get; set; }
        public DateTime AppliedAt { get; set; }
        public int RequestTypeId { get; set; }
        public int GenericRequestId { get; set; }
        public List<int> Approvers { get; set; } = new();
        public string Message { get; set; } = string.Empty;

        public int CompanyId { get; set; }
        public int AppliedByInt { get; set; }
        public List<int>? CustomApproverIds { get; set; }





    }
}
