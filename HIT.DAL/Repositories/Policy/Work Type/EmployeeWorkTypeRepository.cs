using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Policy.Work_Type;
using HIT.DAL.Models.Policy.Work_Type;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Policy.Work_Type
{
    public class EmployeeWorkTypeRepository : BaseRepository, IEmployeeWorkTypeRepository
    {
        private readonly ILogger<EmployeeWorkTypeRepository> _logger;

        public EmployeeWorkTypeRepository(ILogger<EmployeeWorkTypeRepository> logger)
        {
            _logger = logger;
        }

        private async Task<T> WithConnectionAsync<T>(Func<IDbConnection, Task<T>> operation)
        {
            using var connection = DbContextHelper.GetConnection();
            connection.Open();
            return await operation(connection);
        }

        // =====================================================
        // CREATE SINGLE ENTRY
        // =====================================================
        public async Task<EmployeeWorkType> CreateAsync(EmployeeWorkType model)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));

            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    const string sql = @"
                INSERT INTO EmployeeWorkType
                (EmployeeId, WorkTypeId, CategoryId, WorkNatureId, EmploymentTypeId,
                 EffectiveFrom, EffectiveTo, CompanyId, IsActive, CreatedBy, CreatedAt)
                VALUES
                (@EmployeeId, @WorkTypeId, @CategoryId, @WorkNatureId, @EmploymentTypeId,
                 @EffectiveFrom, @EffectiveTo, @CompanyId, @IsActive, @CreatedBy, @CreatedAt);

                SELECT CAST(SCOPE_IDENTITY() AS INT);
            ";

                    var newId = await conn.ExecuteScalarAsync<int>(sql, model);
                    model.EmployeeWorkTypeId = newId;
                    return model;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating EmployeeWorkType for EmployeeId {EmployeeId}", model.EmployeeId);
                throw;
            }
        }

        // =====================================================
        // BULK CREATE
        // =====================================================
        public async Task<List<EmployeeWorkType>> BulkCreateAsync(List<EmployeeWorkType> list)
        {
            if (list == null || list.Count == 0)
                throw new ArgumentException("List cannot be empty");

            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    const string sql = @"
                        INSERT INTO EmployeeWorkType
                        (EmployeeId, WorkTypeId, EffectiveFrom, EffectiveTo,
                         CompanyId, IsActive, CreatedBy, CreatedAt)
                        VALUES
                        (@EmployeeId, @WorkTypeId, @EffectiveFrom, @EffectiveTo,
                         @CompanyId, @IsActive, @CreatedBy, @CreatedAt);

                        SELECT CAST(SCOPE_IDENTITY() AS INT);
                    ";

                    var createdList = new List<EmployeeWorkType>();

                    foreach (var item in list)
                    {
                        var newId = await conn.ExecuteScalarAsync<int>(sql, item);
                        item.EmployeeWorkTypeId = newId;
                        createdList.Add(item);
                    }

                    return createdList;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Bulk insert failed for EmployeeWorkType");
                throw;
            }
        }

        // =====================================================
        // UPDATE
        // =====================================================
        public async Task<EmployeeWorkType?> UpdateAsync(EmployeeWorkType model)
        {
            if (model.EmployeeWorkTypeId <= 0)
                throw new ArgumentException("Invalid EmployeeWorkTypeId");

            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    const string sql = @"
                        UPDATE EmployeeWorkType
                        SET 
                            EmployeeId = @EmployeeId,
                            WorkTypeId = @WorkTypeId,
                            EffectiveFrom = @EffectiveFrom,
                            EffectiveTo = @EffectiveTo,
                            IsActive = @IsActive,
                            UpdatedBy = @UpdatedBy,
                            UpdatedAt = @UpdatedAt
                        WHERE EmployeeWorkTypeId = @EmployeeWorkTypeId
                          AND CompanyId = @CompanyId;
                    ";

                    var rows = await conn.ExecuteAsync(sql, model);
                    if (rows == 0)
                        return null;

                    return await GetByIdAsync(model.EmployeeWorkTypeId, model.CompanyId);
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating EmployeeWorkTypeId {Id}", model.EmployeeWorkTypeId);
                throw;
            }
        }

        // =====================================================
        // GET BY ID
        // =====================================================
        public async Task<EmployeeWorkType?> GetByIdAsync(int id, int companyId)
        {
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    const string sql = @"
                        SELECT *
                        FROM EmployeeWorkType
                        WHERE EmployeeWorkTypeId = @Id
                          AND CompanyId = @CompanyId;
                    ";

                    return await conn.QuerySingleOrDefaultAsync<EmployeeWorkType>(sql,
                        new { Id = id, CompanyId = companyId });
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get EmployeeWorkType by ID {Id}", id);
                throw;
            }
        }

        // =====================================================
        // GET BY EMPLOYEE ID
        // =====================================================
        public async Task<List<EmployeeWorkType>> GetByEmployeeIdAsync(int employeeId, int companyId)
        {
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    const string sql = @"
                        SELECT *
                        FROM EmployeeWorkType
                        WHERE EmployeeId = @EmployeeId
                          AND CompanyId = @CompanyId
                        ORDER BY EffectiveFrom DESC;
                    ";

                    var list = await conn.QueryAsync<EmployeeWorkType>(sql,
                        new { EmployeeId = employeeId, CompanyId = companyId });

                    return list.ToList();
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving EmployeeWorkType for EmployeeId {EmployeeId}", employeeId);
                throw;
            }
        }
        // =====================================================
        // DELETE (SOFT DELETE)
        // =====================================================
        public async Task<bool> DeleteAsync(int id)
        {
            return await WithConnectionAsync(async conn =>
            {
                const string sql = @"
            UPDATE EmployeeWorkType
            SET IsActive = 0,
                UpdatedAt = GETUTCDATE(),
                UpdatedBy = @UpdatedBy
            WHERE EmployeeWorkTypeId = @Id
              AND CompanyId = @CompanyId;
        ";

                var rows = await conn.ExecuteAsync(sql, new
                {
                    Id = id,
                  
                });

                return rows > 0;
            });
        }
        // =====================================================
        // GET ALL (COMPANY)
        // =====================================================
        public async Task<List<EmployeeWorkType>> GetAllAsync(int companyId)
        {
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    const string sql = @"
                        SELECT *
                        FROM EmployeeWorkType
                        WHERE CompanyId = @CompanyId
                        ORDER BY CreatedAt DESC;
                    ";

                    var list = await conn.QueryAsync<EmployeeWorkType>(sql, new { CompanyId = companyId });
                    return list.ToList();
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all EmployeeWorkType for CompanyId {CompanyId}", companyId);
                throw;
            }
        }
        public async Task<EmployeeWorkType?> GetByEmployeeAndWorkTypeAsync(int employeeId, int workTypeId, int companyId)
        {
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    const string sql = @"
                SELECT *
                FROM EmployeeWorkType
                WHERE EmployeeId = @EmployeeId
                  AND WorkTypeId = @WorkTypeId
                  AND CompanyId = @CompanyId
                  AND IsActive = 1;
            ";

                    return await conn.QuerySingleOrDefaultAsync<EmployeeWorkType>(sql, new
                    {
                        EmployeeId = employeeId,
                        WorkTypeId = workTypeId,
                        CompanyId = companyId
                    });
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get EmployeeWorkType for EmployeeId {EmployeeId}, WorkTypeId {WorkTypeId}", employeeId, workTypeId);
                throw;
            }
        }
    }
}
