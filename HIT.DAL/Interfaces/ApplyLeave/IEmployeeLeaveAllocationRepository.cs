using HIT.DAL.Models.ApplyLeave;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.ApplyLeave
{
    public interface IEmployeeLeaveAllocationRepository
    {
        Task<EmployeeLeaveAllocation> SaveOrUpdateAsync(EmployeeLeaveAllocation allocation);
        Task<bool> DeleteAllocationAsync(int allocationId);
        Task<List<EmployeeLeaveAllocation>> GetAllocationsByEmployeeAsync(int employeeId, int companyId);
        Task<List<EmployeeLeaveAllocation>> GetAllAllocationsAsync(int companyId);
        Task<int> BulkInsertAsync(List<EmployeeLeaveAllocation> allocations);
        Task<EmployeeLeaveAllocation> GetAllocationByIdAsync(int allocationId ,  int companyId);



    }
}
