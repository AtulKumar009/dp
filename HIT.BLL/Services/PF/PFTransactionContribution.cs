using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.PF
{
    public class PFTransactionContribution
    {
        

        public int PFTransactionContributionId { get; set; }
        public int PFTransactionId { get; set; }
        public string AccountCode { get; set; }
        public decimal EmployeeShare { get; set; }
        public decimal EmployerShare { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }
    }
}
