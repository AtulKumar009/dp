using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.PF
{
    public class PFTransactionContributionDto
    {
        public int ContributionId { get; set; }   // optional, mainly for updates
        public string Account { get; set; }       // A/C1, A/C20, etc.
        public decimal EmployeeShare { get; set; }
        public decimal EmployerShare { get; set; }
    }
}
