using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.ESI
{
    public class ESIContributionTransactionRequest
    {
        public int EmployeeId { get; set; }
        public int RuleId { get; set; }   
        public int Month { get; set; }
        public int Year { get; set; }

        public decimal PayDays { get; set; }
        public decimal ESIWages { get; set; } 
    }
}
