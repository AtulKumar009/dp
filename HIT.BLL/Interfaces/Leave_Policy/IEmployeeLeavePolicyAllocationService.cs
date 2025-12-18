using HIT.Common.DTOs.Leave_Policy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Leave_Policy
{
    public interface IEmployeeLeavePolicyAllocationService
    {
        // Create allocation
        Task<EmployeeLeavePolicyAllocationResponse> CreateAsync(EmployeeLeavePolicyAllocationRequest request);

        // Get allocation by ID
        Task<EmployeeLeavePolicyAllocationResponse?> GetByIdAsync(int allocationId);

        // Get all allocations for a specific employee
        Task<List<EmployeeLeavePolicyAllocationResponse>> GetByEmployeeAsync(int employeeId);

        // Update allocation
        Task<EmployeeLeavePolicyAllocationResponse?> UpdateAsync(int allocationId, EmployeeLeavePolicyAllocationRequest request);

        // Delete (deactivate) allocation
        Task<bool> DeleteAsync(int allocationId);

        // Get all allocations for the company
        Task<List<EmployeeLeavePolicyAllocationResponse>> GetAllAsync();

        // ==============================
        // Import / Export Excel
        // ==============================

        // Export allocations to Excel (async-friendly)
        Task<byte[]> ExportToExcelAsync();
        // Import allocations from Excel
        Task<List<EmployeeLeavePolicyAllocationResponse>> ImportFromExcelAsync(Stream fileStream);
    }
}
