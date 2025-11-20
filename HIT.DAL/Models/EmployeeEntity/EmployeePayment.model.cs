using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.EmployeeEntity
{
    public class EmployeePayment
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }

        public string PaymentMode { get; set; }  // Enum: BankTransfer, Cheque, Cash, DirectDeposit
        public string AccountHolderName { get; set; }
        public string BankName { get; set; }
        public string AccountNumber { get; set; }
        public string IFSC { get; set; }
        public string AccountType { get; set; }  // Current, Savings
    }
}
