using HIT.Common.DTOs.Expenses;
using HIT.DAL.Models.Expenses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Expenses
{
    public interface IHeaderService
    {
        Task<HeadersResponse?> GetHeaderByIdAsync(int headerId);
        Task<IEnumerable<HeaderEmployee>> GetHeadersByEmployeeIdAsync(int employeeId);
        Task<IEnumerable<HeadersResponse>> GetAllHeadersAsync();
        Task UpdateHeaderAsync(int headerId, HeadersRequest headersRequest);
        Task<HeadersResponse> CreateHeaderAsync(HeadersRequest headersRequest);
    }
}
