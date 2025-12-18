using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.ApproverAllocation;
using HIT.DAL.Interfaces.Leave_Policy;
using HIT.DAL.Models.Leave_Policy;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Leave_Policy
{
    public class EmployeeLeavePolicyAllocationRepository : IEmployeeLeavePolicyAllocationRepository
    {
        private readonly ILogger<EmployeeLeavePolicyAllocationRepository> _logger;

        public EmployeeLeavePolicyAllocationRepository(ILogger<EmployeeLeavePolicyAllocationRepository> logger)
        {
            _logger = logger;
        }

        private async Task<T> WithConnectionAsync<T>(Func<IDbConnection, Task<T>> operation)
        {
            using var connection = DbContextHelper.GetConnection();
            connection.Open();
            try
            {
                return await operation(connection);
            }
            finally
            {
                // auto-dispose
            }
        }

        // ===========================
        // CREATE
        // ===========================
        public async Task<EmployeeLeavePolicyAllocation> CreateAllocationAsync(EmployeeLeavePolicyAllocation allocation)
        {
            if (allocation == null) throw new ArgumentNullException(nameof(allocation));

            const string sql = @"
                INSERT INTO EmployeeLeavePolicyAllocations
                (EmployeeId, LeavePolicyId, AllocatedOn, EffectiveFrom, EffectiveTo, 
                 IsActive, CreatedBy, CreatedAt, CompanyId)
                VALUES
                (@EmployeeId, @LeavePolicyId, @AllocatedOn, @EffectiveFrom, @EffectiveTo,
                 @IsActive, @CreatedBy, @CreatedAt, @CompanyId);

                SELECT CAST(SCOPE_IDENTITY() AS INT);
            ";

            return await WithConnectionAsync(async conn =>
            {
                var newId = await conn.QuerySingleAsync<int>(sql, allocation);
                allocation.AllocationId = newId;
                return allocation;
            });
        }

        // ===========================
        // GET BY ID
        // ===========================
        public async Task<EmployeeLeavePolicyAllocation?> GetAllocationByIdAsync(int allocationId, int companyId)
        {
            const string sql = @"
                SELECT *
                FROM EmployeeLeavePolicyAllocations
                WHERE AllocationId = @AllocationId AND CompanyId = @CompanyId";

            return await WithConnectionAsync(conn =>
                conn.QuerySingleOrDefaultAsync<EmployeeLeavePolicyAllocation>(sql, new { AllocationId = allocationId, CompanyId = companyId })
            );
        }

        // ===========================
        // GET ACTIVE ALLOCATION (Employee + Policy)
        // ===========================
        public async Task<EmployeeLeavePolicyAllocation?> GetActiveAllocationAsync(int employeeId, int policyId, int companyId)
        {
            const string sql = @"
                SELECT *
                FROM EmployeeLeavePolicyAllocations
                WHERE EmployeeId = @EmployeeId 
                  AND LeavePolicyId = @PolicyId
                  AND CompanyId = @CompanyId
                  AND IsActive = 1
                  AND (EffectiveTo IS NULL OR EffectiveTo > GETUTCDATE())";

            return await WithConnectionAsync(conn =>
                conn.QuerySingleOrDefaultAsync<EmployeeLeavePolicyAllocation>(sql, new { EmployeeId = employeeId, PolicyId = policyId, CompanyId = companyId })
            );
        }

        // ===========================
        // GET ALL BY EMPLOYEE
        // ===========================
        public async Task<List<EmployeeLeavePolicyAllocation>> GetAllocationsByEmployeeIdAsync(int employeeId, int companyId)
        {
            const string sql = @"
                SELECT *
                FROM EmployeeLeavePolicyAllocations
                WHERE EmployeeId = @EmployeeId
                  AND CompanyId = @CompanyId
                ORDER BY AllocatedOn DESC";

            return await WithConnectionAsync(async conn =>
                (await conn.QueryAsync<EmployeeLeavePolicyAllocation>(sql, new { EmployeeId = employeeId, CompanyId = companyId })).AsList()
            );
        }

        // ===========================
        // UPDATE FULL ALLOCATION
        // ===========================
        public async Task<EmployeeLeavePolicyAllocation> UpdateAllocationAsync(EmployeeLeavePolicyAllocation allocation, int companyId)
        {
            const string sql = @"
                UPDATE EmployeeLeavePolicyAllocations
                SET EmployeeId = @EmployeeId,
                    LeavePolicyId = @LeavePolicyId,
                    AllocatedOn = @AllocatedOn,
                    EffectiveFrom = @EffectiveFrom,
                    EffectiveTo = @EffectiveTo,
                    IsActive = @IsActive,
                    UpdatedBy = @UpdatedBy,
                    UpdatedAt = @UpdatedAt
                WHERE AllocationId = @AllocationId AND CompanyId = @CompanyId";

            var parameters = new
            {
                allocation.AllocationId,
                allocation.EmployeeId,
                allocation.LeavePolicyId,
                allocation.AllocatedOn,
                allocation.EffectiveFrom,
                allocation.EffectiveTo,
                allocation.IsActive,
                allocation.UpdatedBy,
                UpdatedAt = allocation.UpdatedAt ?? DateTime.UtcNow,
                CompanyId = companyId
            };

            await WithConnectionAsync(conn => conn.ExecuteAsync(sql, parameters));

            return await GetAllocationByIdAsync(allocation.AllocationId, companyId)
                   ?? throw new InvalidOperationException("Updated allocation not found");
        }

        // ===========================
        // DEACTIVATE ALLOCATION
        // ===========================
        public async Task<bool> DeactivateAllocationAsync(int allocationId, int updatedBy, int companyId)
        {
            const string sql = @"
                UPDATE EmployeeLeavePolicyAllocations
                SET IsActive = 0,
                    UpdatedBy = @UpdatedBy,
                    UpdatedAt = @UpdatedAt
                WHERE AllocationId = @AllocationId AND CompanyId = @CompanyId";

            var rows = await WithConnectionAsync(conn =>
                conn.ExecuteAsync(sql, new { AllocationId = allocationId, UpdatedBy = updatedBy, UpdatedAt = DateTime.UtcNow, CompanyId = companyId })
            );

            return rows > 0;
        }

        // ===========================
        // UPDATE EFFECTIVE DATES
        // ===========================
        public async Task<bool> UpdateEffectiveDatesAsync(int allocationId, DateTime? effectiveFrom, DateTime? effectiveTo, int updatedBy, int companyId)
        {
            const string sql = @"
                UPDATE EmployeeLeavePolicyAllocations
                SET EffectiveFrom = @EffectiveFrom,
                    EffectiveTo = @EffectiveTo,
                    UpdatedBy = @UpdatedBy,
                    UpdatedAt = @UpdatedAt
                WHERE AllocationId = @AllocationId AND CompanyId = @CompanyId";

            var rows = await WithConnectionAsync(conn =>
                conn.ExecuteAsync(sql, new { AllocationId = allocationId, EffectiveFrom = effectiveFrom, EffectiveTo = effectiveTo, UpdatedBy = updatedBy, UpdatedAt = DateTime.UtcNow, CompanyId = companyId })
            );

            return rows > 0;
        }

        // ===========================
        // GET ALL
        // ===========================
        public async Task<List<EmployeeLeavePolicyAllocation>> GetAllAsync(int companyId)
        {
            const string sql = @"
                SELECT *
                FROM EmployeeLeavePolicyAllocations
                WHERE CompanyId = @CompanyId
                ORDER BY AllocationId DESC";

            return await WithConnectionAsync(async conn =>
                (await conn.QueryAsync<EmployeeLeavePolicyAllocation>(sql, new { CompanyId = companyId })).AsList()
            );
        }

        // ===========================
        // GET ACTIVE ALLOCATIONS BY EMPLOYEE
        // ===========================
        public async Task<List<EmployeeLeavePolicyAllocation>> GetActiveAllocationsByEmployeeIdAsync(int employeeId, int companyId)
        {
            const string sql = @"
                SELECT *
                FROM EmployeeLeavePolicyAllocations
                WHERE EmployeeId = @EmployeeId
                  AND CompanyId = @CompanyId
                  AND IsActive = 1
                  AND (EffectiveTo IS NULL OR EffectiveTo > GETUTCDATE())
                ORDER BY AllocatedOn DESC";

            return await WithConnectionAsync(async conn =>
                (await conn.QueryAsync<EmployeeLeavePolicyAllocation>(sql, new { EmployeeId = employeeId, CompanyId = companyId })).AsList()
            );
        }
    }
}
