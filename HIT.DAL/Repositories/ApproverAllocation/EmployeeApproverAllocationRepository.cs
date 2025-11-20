using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.ApproverAllocation;
using HIT.DAL.Models.ApproverAllocation;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.ApproverAllocation
{
    public class EmployeeApproverAllocationRepository
        : BaseRepository, IEmployeeApproverAllocationRepository
    {
        private readonly ILogger<EmployeeApproverAllocationRepository> _logger;

        public EmployeeApproverAllocationRepository(
            ILogger<EmployeeApproverAllocationRepository> logger)
        {
            _logger = logger;
        }

        private async Task<T> WithConnectionAsync<T>(Func<IDbConnection, Task<T>> op)
        {
            using var conn = DbContextHelper.GetConnection();
            conn.Open();
            return await op(conn);
        }

        // ============================================================
        // CREATE DEFAULT APPROVER
        // ============================================================
        public async Task<int> CreateAsync(EmployeeApproverAllocation model)
        {
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    const string sql = @"
                        INSERT INTO EmployeeApproverAllocation
                        (EmployeeId, ApproverId, CompanyId, IsActive, CreatedBy, CreatedDate)
                        VALUES
                        (@EmployeeId, @ApproverId, @CompanyId, @IsActive, @CreatedBy, GETDATE());

                        SELECT CAST(SCOPE_IDENTITY() AS INT);";

                    return await conn.QuerySingleAsync<int>(sql, model);
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error creating default approver for EmployeeId {Eid}", model.EmployeeId);
                throw;
            }
        }

        // ============================================================
        // UPDATE DEFAULT APPROVER
        // ============================================================
        public async Task<bool> UpdateAsync(EmployeeApproverAllocation model)
        {
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    const string sql = @"
                        UPDATE EmployeeApproverAllocation
                        SET ApproverId = @ApproverId,
                            IsActive = @IsActive,
                            UpdatedBy = @UpdatedBy,
                            UpdatedDate = GETDATE()
                        WHERE EmployeeId = @EmployeeId
                          AND CompanyId = @CompanyId";

                    var rows = await conn.ExecuteAsync(sql, model);
                    return rows > 0;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error updating default approver for EmployeeId {Eid}", model.EmployeeId);
                throw;
            }
        }

        // ============================================================
        // GET DEFAULT APPROVER FOR GIVEN EMPLOYEE
        // ============================================================
        public async Task<EmployeeApproverAllocation?> GetByEmployeeIdAsync(int employeeId, int companyId)
        {
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    const string sql = @"
                        SELECT *
                        FROM EmployeeApproverAllocation
                        WHERE EmployeeId = @EmployeeId
                          AND CompanyId = @CompanyId
                          AND IsActive = 1";

                    return await conn.QueryFirstOrDefaultAsync<EmployeeApproverAllocation>(
                        sql, new { EmployeeId = employeeId, CompanyId = companyId });
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error fetching approver allocation for EmployeeId {Eid}", employeeId);
                throw;
            }
        }

        // ============================================================
        // GET ALL APPROVER MAPPINGS FOR A COMPANY
        // ============================================================
        public async Task<List<EmployeeApproverAllocation>> GetAllForCompanyAsync(int companyId)
        {
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    const string sql = @"
                        SELECT *
                        FROM EmployeeApproverAllocation
                        WHERE CompanyId = @CompanyId
                        ORDER BY EmployeeId ASC";

                    var list = await conn.QueryAsync<EmployeeApproverAllocation>(
                        sql, new { CompanyId = companyId });

                    return list.ToList();
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error fetching approver allocations for company {Cid}", companyId);
                throw;
            }
        }

        // ============================================================
        // DELETE / DEACTIVATE APPROVER MAPPING
        // ============================================================
        public async Task<bool> DeactivateAsync(int employeeId, int companyId, int updatedBy)
        {
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    const string sql = @"
                        UPDATE EmployeeApproverAllocation
                        SET IsActive = 0,
                            UpdatedBy = @UpdatedBy,
                            UpdatedDate = GETDATE()
                        WHERE EmployeeId = @EmployeeId
                          AND CompanyId = @CompanyId";

                    var rows = await conn.ExecuteAsync(sql,
                        new { EmployeeId = employeeId, CompanyId = companyId, UpdatedBy = updatedBy });

                    return rows > 0;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error deactivating approver allocation for EmployeeId {Eid}", employeeId);
                throw;
            }
        }
    }
}
