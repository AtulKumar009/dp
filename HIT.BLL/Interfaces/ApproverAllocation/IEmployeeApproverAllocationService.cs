using HIT.Common.DTOs.ApproverAllocation;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.ApproverAllocation
{
    public interface IEmployeeApproverAllocationService
    {
        Task<EmployeeApproverAllocationResponse> CreateAsync(EmployeeApproverAllocationRequest request);
        Task<EmployeeApproverAllocationUpdateResponse> UpdateAsync(EmployeeApproverAllocationRequest request);
        Task<EmployeeApproverAllocationResponse?> GetByEmployeeIdAsync(int employeeId);
        Task<List<EmployeeApproverAllocationResponse>> GetAllAsync();
        Task<bool> DeactivateAsync(int employeeId);
    }
}
