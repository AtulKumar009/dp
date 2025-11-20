using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.PF
{
    public class PFTransactionRequest
    {
        public int EmployeeId { get; set; }             // Required
        public DateTime PayrollMonth { get; set; }      // Required (YYYY-MM-01)

    }
}
