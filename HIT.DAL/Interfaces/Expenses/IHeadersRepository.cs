using HIT.DAL.Models.Expenses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Expenses
{
    public interface IHeadersRepository
    {
        Task<int> CreateHeaderAsync(Headers header, List<int> allowedUserIds); // updated signature
        Task<Headers?> GetHeaderByIdAsync(int headerId, int companyId);
        Task<List<Headers>> GetHeadersByEmployeeIdAsync(int companyId, int employeeId);


        Task<List<Headers>> GetAllHeadersAsync(int companyId);
        Task UpdateHeaderAsync(Headers header, List<int> allowedUserIds); // add or update as needed
    }
}
