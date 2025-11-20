using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Attendance;
using HIT.DAL.Models.Attendance;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Attendance
{
    public class EmployeeOTPermissionRepository : IEmployeeOTPermissionRepository
    {
        private readonly ILogger<EmployeeOTPermissionRepository> _logger;

        public EmployeeOTPermissionRepository(ILogger<EmployeeOTPermissionRepository> logger)
        {
            _logger = logger;
        }

        private async Task<T> WithConnectionAsync<T>(Func<IDbConnection, Task<T>> operation)
        {
            using var connection = DbContextHelper.GetConnection();
            connection.Open();
            return await operation(connection);
        }

        // ===== GET BY EMPLOYEE ID =====
        public async Task<EmployeeOTPermission?> GetByEmployeeIdAsync(int employeeId, int companyId)
        {
            const string sql = @"
                SELECT Id, EmployeeId, CompanyId, IsAllowed, MaxOTHoursPerDay, CreatedAt, CreatedBy
                FROM EmployeeOTPermission
                WHERE EmployeeId = @EmployeeId AND CompanyId = @CompanyId";

            try
            {
                return await WithConnectionAsync(conn =>
                    conn.QuerySingleOrDefaultAsync<EmployeeOTPermission>(sql, new { EmployeeId = employeeId, CompanyId = companyId })
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Failed to fetch OT permission for EmployeeId={EmployeeId}, CompanyId={CompanyId}", employeeId, companyId);
                throw;
            }
        }

        // ===== GET ALL BY COMPANY ID =====
        public async Task<List<EmployeeOTPermission>> GetAllByCompanyIdAsync(int companyId)
        {
            const string sql = @"
                SELECT Id, EmployeeId, CompanyId, IsAllowed, MaxOTHoursPerDay, CreatedAt, CreatedBy
                FROM EmployeeOTPermission
                WHERE CompanyId = @CompanyId";

            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    var result = await conn.QueryAsync<EmployeeOTPermission>(sql, new { CompanyId = companyId });
                    return result.ToList();
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Failed to fetch OT permissions for CompanyId={CompanyId}", companyId);
                throw;
            }
        }

        // ===== CREATE OR UPDATE =====
        public async Task<int> CreateOrUpdateAsync(EmployeeOTPermission permission)
        {
            if (permission == null)
                throw new ArgumentNullException(nameof(permission));

            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    // Check if record exists
                    var existing = await conn.QuerySingleOrDefaultAsync<int?>(
                        "SELECT Id FROM EmployeeOTPermission WHERE EmployeeId = @EmployeeId AND CompanyId = @CompanyId",
                        new { permission.EmployeeId, permission.CompanyId });

                    if (existing.HasValue)
                    {
                        // Update existing
                        const string updateSql = @"
                            UPDATE EmployeeOTPermission
                            SET IsAllowed = @IsAllowed,
                                MaxOTHoursPerDay = @MaxOTHoursPerDay,
                                CreatedBy = @CreatedBy,
                                CreatedAt = @CreatedAt
                            WHERE Id = @Id";

                        await conn.ExecuteAsync(updateSql, new
                        {
                            permission.IsAllowed,
                            permission.MaxOTHoursPerDay,
                            permission.CreatedBy,
                            permission.CreatedAt,
                            Id = existing.Value
                        });

                        return existing.Value;
                    }
                    else
                    {
                        // Insert new
                        const string insertSql = @"
                            INSERT INTO EmployeeOTPermission (EmployeeId, CompanyId, IsAllowed, MaxOTHoursPerDay, CreatedBy, CreatedAt)
                            VALUES (@EmployeeId, @CompanyId, @IsAllowed, @MaxOTHoursPerDay, @CreatedBy, @CreatedAt);
                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        var newId = await conn.QuerySingleAsync<int>(insertSql, permission);
                        return newId;
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Failed to create/update OT permission for EmployeeId={EmployeeId}, CompanyId={CompanyId}", permission.EmployeeId, permission.CompanyId);
                throw;
            }
        }

        // ===== UPDATE ONLY =====
        public async Task<int> UpdateAsync(EmployeeOTPermission permission)
        {
            if (permission == null)
                throw new ArgumentNullException(nameof(permission));

            const string updateSql = @"
                UPDATE EmployeeOTPermission
                SET IsAllowed = @IsAllowed,
                    MaxOTHoursPerDay = @MaxOTHoursPerDay,
                    CreatedBy = @CreatedBy,
                    CreatedAt = @CreatedAt
                WHERE Id = @Id";

            try
            {
                return await ExecuteAsync(updateSql, permission);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Failed to update OT permission for Id={Id}", permission.Id);
                throw;
            }
        }

        #region Private Helpers
        private async Task<int> ExecuteAsync(string sql, object param)
        {
            return await WithConnectionAsync(conn => conn.ExecuteAsync(sql, param));
        }
        #endregion
    }
}
