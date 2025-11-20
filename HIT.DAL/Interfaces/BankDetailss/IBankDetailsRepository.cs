using HIT.DAL.Models.Bank_Details;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.BankDetailss
{
    public interface IBankDetailsRepository
    {
        Task<int> CreateBankDetailsAsync(BankDetails bankDetails);
        Task<IEnumerable<BankDetails>> GetAllBankDetailssAsync(int companyId);
        Task<List<BankDetails>> GetBankDetailsByEmployeeIdAsync(int employeeId, int companyId);
        Task<bool> UpdateBankDetailsAsync(BankDetails bankDetails);
    }
}
