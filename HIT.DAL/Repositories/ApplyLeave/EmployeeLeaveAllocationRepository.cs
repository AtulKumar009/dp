using Dapper;
using HIT.DAL.db;
using HIT.DAL.Exceptions;
using HIT.DAL.Interfaces.ApplyLeave;
using HIT.DAL.Models.ApplyLeave;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.ApplyLeave
{
    public class EmployeeLeaveAllocationRepository : BaseRepository, IEmployeeLeaveAllocationRepository
    {
        private readonly ILogger<EmployeeLeaveAllocationRepository> _logger;

        public EmployeeLeaveAllocationRepository(ILogger<EmployeeLeaveAllocationRepository> logger)
        {
            _logger = logger;
        }

        private async Task<T> WithConnectionAsync<T>(Func<IDbConnection, Task<T>> operation)
        {
            using var connection = DbContextHelper.GetConnection();
            connection.Open();
            return await operation(connection);
        }

        // ===== CREATE OR UPDATE ALLOCATION =====
        public async Task<EmployeeLeaveAllocation> SaveOrUpdateAsync(EmployeeLeaveAllocation allocation)
        {
            if (allocation == null) throw new ArgumentNullException(nameof(allocation));

            try
            {
                return await WithConnectionAsync(async connection =>
                {
                    if (allocation.AllocationId > 0)
                    {
                        // Update
                        const string updateSql = @"
                        UPDATE EmployeeLeaveAllocations SET
                            EmployeeId=@EmployeeId,
                            LeaveTypeId=@LeaveTypeId,
                            CompanyId=@CompanyId,
                            TotalLeavesAllocated=@TotalLeavesAllocated,
                            LeavesTaken=@LeavesTaken,
                            LeavesRemaining=@LeavesRemaining,
                            Year=@Year,
                            IsActive=@IsActive,
                            UpdatedBy=@UpdatedBy,
                            UpdatedOn=@UpdatedOn
                        WHERE AllocationId=@AllocationId AND CompanyId=@CompanyId";

                        await connection.ExecuteAsync(updateSql, new
                        {
                            allocation.EmployeeId,
                            allocation.LeaveTypeId,
                            allocation.CompanyId,
                            allocation.TotalLeavesAllocated,
                            allocation.LeavesTaken,
                            allocation.LeavesRemaining,
                            allocation.Year,
                            allocation.IsActive,
                            allocation.UpdatedBy,
                            UpdatedOn = DateTime.UtcNow,
                            allocation.AllocationId
                        });

                        return allocation;
                    }
                    else
                    {
                        // Insert
                        const string insertSql = @"
                        INSERT INTO EmployeeLeaveAllocations
                        (EmployeeId, LeaveTypeId, CompanyId, TotalLeavesAllocated, LeavesTaken, LeavesRemaining, Year, IsActive, CreatedBy, CreatedOn)
                        VALUES
                        (@EmployeeId, @LeaveTypeId, @CompanyId, @TotalLeavesAllocated, @LeavesTaken, @LeavesRemaining, @Year, @IsActive, @CreatedBy, @CreatedOn);
                        SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        var newId = await connection.QuerySingleAsync<int>(insertSql, new
                        {
                            allocation.EmployeeId,
                            allocation.LeaveTypeId,
                            allocation.CompanyId,
                            allocation.TotalLeavesAllocated,
                            allocation.LeavesTaken,
                            allocation.LeavesRemaining,
                            allocation.Year,
                            allocation.IsActive,
                            allocation.CreatedBy,
                            CreatedOn = DateTime.UtcNow
                        });

                        allocation.AllocationId = newId;
                        return allocation;
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving or updating leave allocation for EmployeeId {EmployeeId}", allocation.EmployeeId);
                throw new EmployeeLeaveAllocationException("Something went wrong while saving leave allocation. Please try again.");
            }
        }

        // ===== GET ALL ALLOCATIONS BY COMPANY =====
        public async Task<List<EmployeeLeaveAllocation>> GetAllAllocationsAsync(int companyId)
        {
            try
            {
                return await WithConnectionAsync(async connection =>
                {
                    const string sql = "SELECT * FROM EmployeeLeaveAllocations WHERE CompanyId=@CompanyId ORDER BY CreatedOn DESC";
                    var allocations = (await connection.QueryAsync<EmployeeLeaveAllocation>(sql, new { CompanyId = companyId })).ToList();
                    return allocations;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all leave allocations for CompanyId {CompanyId}", companyId);
                throw new EmployeeLeaveAllocationException("Failed to load leave allocations.");
            }
        }

        // ===== GET ALLOCATION BY EMPLOYEE & COMPANY =====
        public async Task<List<EmployeeLeaveAllocation>> GetAllocationsByEmployeeAsync(int employeeId, int companyId)
        {
            try
            {
                return await WithConnectionAsync(async connection =>
                {
                    const string sql = @"
                        SELECT * FROM EmployeeLeaveAllocations
                        WHERE EmployeeId=@EmployeeId AND CompanyId=@CompanyId
                        ORDER BY Year DESC, CreatedOn DESC";

                    var allocations = (await connection.QueryAsync<EmployeeLeaveAllocation>(sql, new { EmployeeId = employeeId, CompanyId = companyId })).ToList();
                    return allocations;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching allocations for EmployeeId {EmployeeId} in CompanyId {CompanyId}", employeeId, companyId);
                throw new EmployeeLeaveAllocationException("Failed to load leave allocations for the employee.");
            }
        }

        // ===== BULK INSERT =====
        public async Task<int> BulkInsertAsync(List<EmployeeLeaveAllocation> allocations)
        {
            if (allocations == null || !allocations.Any())
                return 0;

            using var connection = DbContextHelper.GetConnection();
            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                const string insertSql = @"
                INSERT INTO EmployeeLeaveAllocations
                (EmployeeId, LeaveTypeId, CompanyId, TotalLeavesAllocated, LeavesTaken, LeavesRemaining, Year, IsActive, CreatedBy, CreatedOn)
                VALUES
                (@EmployeeId, @LeaveTypeId, @CompanyId, @TotalLeavesAllocated, @LeavesTaken, @LeavesRemaining, @Year, @IsActive, @CreatedBy, @CreatedOn);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

                foreach (var allocation in allocations)
                {
                    var newId = await connection.QuerySingleAsync<int>(insertSql, new
                    {
                        allocation.EmployeeId,
                        allocation.LeaveTypeId,
                        allocation.CompanyId,
                        allocation.TotalLeavesAllocated,
                        allocation.LeavesTaken,
                        allocation.LeavesRemaining,
                        allocation.Year,
                        allocation.IsActive,
                        allocation.CreatedBy,
                        CreatedOn = DateTime.UtcNow
                    }, transaction);

                    allocation.AllocationId = newId;
                }

                transaction.Commit();
                return allocations.Count;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                _logger.LogError(ex, "Error bulk inserting leave allocations.");
                throw new EmployeeLeaveAllocationException("Failed to bulk insert leave allocations. Please try again.");
            }
        }

        // ===== GET ALLOCATION BY ID & COMPANY =====
        public async Task<EmployeeLeaveAllocation> GetAllocationByIdAsync(int allocationId, int companyId)
        {
            try
            {
                return await WithConnectionAsync(async connection =>
                {
                    const string sql = "SELECT * FROM EmployeeLeaveAllocations WHERE AllocationId=@AllocationId AND CompanyId=@CompanyId";
                    var allocation = await connection.QueryFirstOrDefaultAsync<EmployeeLeaveAllocation>(sql, new { AllocationId = allocationId, CompanyId = companyId });
                    return allocation;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching allocation with ID {AllocationId} for CompanyId {CompanyId}", allocationId, companyId);
                throw new EmployeeLeaveAllocationException("Failed to fetch leave allocation. Please try again.");
            }
        }

        // ===== DELETE ALLOCATION =====
        public async Task<bool> DeleteAllocationAsync(int allocationId)
        {
            try
            {
                return await WithConnectionAsync(async connection =>
                {
                    const string sql = "DELETE FROM EmployeeLeaveAllocations WHERE AllocationId=@AllocationId";
                    var rows = await connection.ExecuteAsync(sql, new { AllocationId = allocationId });
                    return rows > 0;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting leave allocation {AllocationId}", allocationId);
                throw new EmployeeLeaveAllocationException("Failed to delete leave allocation. Please try again.");
            }
        }
    }
}
