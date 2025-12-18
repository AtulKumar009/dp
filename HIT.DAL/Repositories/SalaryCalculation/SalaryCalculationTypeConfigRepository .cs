using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.SalaryCalculation;
using HIT.DAL.Models.SalaryCalculation;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.SalaryCalculation
{
    public class SalaryCalculationTypeConfigRepository : BaseRepository, ISalaryCalculationTypeConfigRepository
    {
        private readonly ILogger<SalaryCalculationTypeConfigRepository> _logger;

        public SalaryCalculationTypeConfigRepository(ILogger<SalaryCalculationTypeConfigRepository> logger)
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
                // Auto-dispose handled
            }
        }

        // ============================================================
        // CREATE
        // ============================================================
        public async Task<int> CreateAsync(SalaryCalculationTypeConfig model)
        {
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    const string sql = @"
                INSERT INTO SalaryCalculationTypeConfig 
                    (CompanyId, CalculationType, CreatedAt, CreatedBy)
                VALUES 
                    (@CompanyId, @CalculationType, @CreatedAt, @CreatedBy);

                SELECT CAST(SCOPE_IDENTITY() AS INT);
            ";

                    // ID comes from DB, client does NOT set it
                    var id = await conn.QuerySingleAsync<int>(sql, model);
                    return id;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Failed to create SalaryCalculationTypeConfig for CompanyId {CompanyId}",
                    model.CompanyId);
                throw;
            }
        }
        public async Task<List<SalaryCalculationTypeConfig>> GetByCompanyIdAsync(int companyId)
        {
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    const string sql = @"
                 SELECT TOP 1
            Id,
            CompanyId,
            CalculationType,
            CreatedAt,
            CreatedBy,
            UpdatedAt,
            UpdatedBy
        FROM SalaryCalculationTypeConfig
        WHERE CompanyId = @CompanyId";

                    var result = await conn.QueryAsync<SalaryCalculationTypeConfig>(sql, new { CompanyId = companyId });
                    return result.ToList();
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch SalaryCalculationTypeConfig for CompanyId {CompanyId}", companyId);
                throw;
            }
        }
        // ============================================================
        // UPDATE
        // ============================================================
        public async Task<bool> UpdateAsync(SalaryCalculationTypeConfig model)
        {
            if (model.Id <= 0)
                throw new ArgumentException("Invalid Id");

            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    const string sql = @"
                UPDATE SalaryCalculationTypeConfig
                SET 
                    CompanyId       = @CompanyId,
                    CalculationType = @CalculationType,
                    UpdatedAt       = @UpdatedAt,
                    UpdatedBy       = @UpdatedBy
                WHERE Id = @Id;
            ";

                    var rows = await conn.ExecuteAsync(sql, model);
                    return rows > 0;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Failed to update SalaryCalculationTypeConfig Id {Id}", model.Id);
                throw;
            }
        }

        // ============================================================
        // DELETE
        // ============================================================
        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    const string sql = @"DELETE FROM SalaryCalculationTypeConfig WHERE Id = @Id";
                    var rows = await conn.ExecuteAsync(sql, new { Id = id });
                    return rows > 0;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete SalaryCalculationTypeConfig Id {Id}", id);
                throw;
            }
        }

        // ============================================================
        // GET BY ID
        // ============================================================
        public async Task<SalaryCalculationTypeConfig?> GetByIdAsync(int id)
        {
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    const string sql = @"SELECT * FROM SalaryCalculationTypeConfig WHERE Id = @Id";
                    return await conn.QuerySingleOrDefaultAsync<SalaryCalculationTypeConfig>(sql, new { Id = id });
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Failed to fetch SalaryCalculationTypeConfig Id {Id}", id);
                throw;
            }
        }

        // ============================================================
        // GET BY COMPANY ID
        // ============================================================
      
        // ============================================================
        // GET ALL (OPTIONAL)
        // ============================================================
        public async Task<List<SalaryCalculationTypeConfig>> GetAllAsync()
        {
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    const string sql = @"SELECT * FROM SalaryCalculationTypeConfig";
                    return (await conn.QueryAsync<SalaryCalculationTypeConfig>(sql)).ToList();
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch all SalaryCalculationTypeConfigs.");
                throw;
            }
        }
        public async Task<SalaryCalculationTypeConfig?> GetByCompanyIdAndTypeAsync(int companyId, int calculationType)
        {
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    const string sql = @"
                SELECT TOP 1 *
                FROM SalaryCalculationTypeConfig
                WHERE CompanyId = @CompanyId
                  AND CalculationType = @CalculationType";

                    return await conn.QuerySingleOrDefaultAsync<SalaryCalculationTypeConfig>(
                        sql, new { CompanyId = companyId, CalculationType = calculationType });
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Failed to fetch SalaryCalculationTypeConfig for CompanyId {CompanyId} and CalculationType {CalculationType}",
                    companyId, calculationType);
                throw;
            }
        }
    }
}
