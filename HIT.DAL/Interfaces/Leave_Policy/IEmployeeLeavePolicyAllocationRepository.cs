using HIT.DAL.Models.Leave_Policy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Leave_Policy
{
    public interface IEmployeeLeavePolicyAllocationRepository
    {
        // CREATE
        Task<EmployeeLeavePolicyAllocation> CreateAllocationAsync(EmployeeLeavePolicyAllocation allocation);

        // GET BY ID
        Task<EmployeeLeavePolicyAllocation?> GetAllocationByIdAsync(int allocationId, int companyId);

        // GET ACTIVE ALLOCATION (Employee + Policy)
        Task<EmployeeLeavePolicyAllocation?> GetActiveAllocationAsync(int employeeId, int policyId, int companyId);

        // GET ALL BY EMPLOYEE
        Task<List<EmployeeLeavePolicyAllocation>> GetAllocationsByEmployeeIdAsync(int employeeId, int companyId);

        // UPDATE FULL ALLOCATION
        Task<EmployeeLeavePolicyAllocation> UpdateAllocationAsync(EmployeeLeavePolicyAllocation allocation, int companyId);

        // DEACTIVATE ALLOCATION
        Task<bool> DeactivateAllocationAsync(int allocationId, int updatedBy, int companyId);

        // UPDATE ONLY EFFECTIVE DATES
        Task<bool> UpdateEffectiveDatesAsync(int allocationId, DateTime? effectiveFrom, DateTime? effectiveTo, int updatedBy, int companyId);

        // GET EVERYTHING BY COMPANY
        Task<List<EmployeeLeavePolicyAllocation>> GetAllAsync(int companyId);

        // GET ACTIVE ALLOCATIONS (Employee-level)
        Task<List<EmployeeLeavePolicyAllocation>> GetActiveAllocationsByEmployeeIdAsync(int employeeId, int companyId);
    }
}
