using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.BankDetailss
{
    public class BankDetailsResponse
    {
        public int BankDetailId { get; set; }
        public string BankName { get; set; }

        public string AccountNumber { get; set; }
        public string IFSCCode { get; set; }
        public string AccountType { get; set; }
        public string BranchName { get; set; }
        public string BranchAddress { get; set; }

        public string? AccountHolderName { get; set; }
        public string PaymentMode { get; set; }
        public int CompanyId { get; set; }
        public int  EmployeeId { get; set; }

    }
}
