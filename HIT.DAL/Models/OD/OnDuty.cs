using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.OD
{
    public class OnDuty
    {
        public int OnDutyID { get; set; }

        public DateTime InDateTime { get; set; }
        public DateTime OutDateTime { get; set; }
       
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        public string Reason { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int StatusId { get; set; }

        public string AppliedBy { get; set; }
        public int AppliedByInt { get; set; }
        public DateTime AppliedAt { get; set; }
        public int CompanyId { get; set; }
        public List<int>? CustomApproverIds { get; set; }



    }
}
