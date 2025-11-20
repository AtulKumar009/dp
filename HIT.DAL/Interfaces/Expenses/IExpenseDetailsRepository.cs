using HIT.DAL.Models.Expenses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Expenses
{
    public interface IExpenseDetailsRepository
    {

        Task<int> CreateExpenseDetailsAsync(ExpenseDetails expenseDetails);
        Task<ExpenseDetails> GetExpenseDetailsByIdAsync(int expenseDetailsId, int companyId);
        Task<List<ExpenseDetails>> GetExpenseDetailsByEmployeeIdAsync(int employeeId, int companyId);

        Task<List<ExpenseDetails>> GetAllExpenseDetailsAsync( int companyId);
        Task UpdateExpenseStatusAsync(int expenseDetailsId, int statusId, int companyId);

    }
}
