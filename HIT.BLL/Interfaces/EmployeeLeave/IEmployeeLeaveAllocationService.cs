using HIT.Common.DTOs.EmployeeLeave;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.EmployeeLeave
{
    public interface IEmployeeLeaveAllocationService
    {
        Task<EmployeeLeaveAllocationResponse> CreateAllocationAsync(EmployeeLeaveAllocationRequest request);
        Task<EmployeeLeaveAllocationResponse> UpdateAllocationAsync(EmployeeLeaveAllocationUpdateRequest request);
        Task<List<EmployeeLeaveAllocationResponse>> GetAllAllocationsAsync();
        Task<List<EmployeeLeaveAllocationResponse>> GetAllocationsByEmployeeAsync(int employeeId);
        Task<bool> DeleteAllocationAsync(int allocationId);
        Task<int> BulkAllocateLeavesAsync(List<EmployeeLeaveAllocationRequest> requests);

        // Excel Import/Export
        Task<byte[]> ExportAllocationsToExcelAsync();
        Task<List<EmployeeLeaveAllocationResponse>> ImportAllocationsFromExcelAsync(Stream fileStream);
        Task<int> GetRemainingLeavesAsync(int employeeId, int leaveTypeId, int year, int leavesToUse = 0);
    }
}
