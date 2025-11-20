using HIT.Common.DTOs.Expenses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Expenses
{
    public interface IExpenseDetailsService
    {
        Task<ExpenseDetailsResponse> CreateExpenseDetailsAsync(ExpenseDetailsRequest expenseDetailsRequest);
        Task<ExpenseDetailsResponse?> GetExpenseDetailsByIdAsync(int expenseDetailsId);
        Task<List<ExpenseDetailsResponse>> GetAllExpenseDetailsAsync();
        Task<bool> UpdateExpenseDetailsStatusAsync(int expenseDetailsId, int statusId);
        Task<List<ExpenseDetailsResponse>> GetExpenseDetailsByEmployeeIdAsync(int employeeId);

    }
}
