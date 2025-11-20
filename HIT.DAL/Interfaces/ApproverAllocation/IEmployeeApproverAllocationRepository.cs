using HIT.DAL.Models.ApproverAllocation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.ApproverAllocation
{
    public interface IEmployeeApproverAllocationRepository
    {
        Task<int> CreateAsync(EmployeeApproverAllocation model);
        Task<bool> UpdateAsync(EmployeeApproverAllocation model);
        Task<EmployeeApproverAllocation?> GetByEmployeeIdAsync(int employeeId, int companyId);
        Task<List<EmployeeApproverAllocation>> GetAllForCompanyAsync(int companyId);
        Task<bool> DeactivateAsync(int employeeId, int companyId, int updatedBy);
    }
}
