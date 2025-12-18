using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Policy.Compliance;
using HIT.DAL.Models.Policy.Compliance;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Policy.Compliance
{
    public class ComplianceRepository : IComplianceRepository
    {
        public async Task<int> CreateComplianceAsync(ComplianceMaster model)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = @"
                    INSERT INTO ComplianceMaster
                    (ComplianceName, ComplianceCode, IsEnabled, Description, CreatedBy, CreatedAt, Status, ApplicableStates, RuleCount, CompanyId, IsDeleted)
                    VALUES
                    (@ComplianceName, @ComplianceCode, @IsEnabled, @Description, @CreatedBy, @CreatedAt, @Status, @ApplicableStates, @RuleCount, @CompanyId, 0);
                    SELECT CAST(SCOPE_IDENTITY() as int);";

                return await connection.QuerySingleAsync<int>(sql, model);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] CreateComplianceAsync failed: {ex.Message}");
                throw;
            }
        }

        public async Task<int> UpdateComplianceAsync(int id, ComplianceMaster model)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = @"
                    UPDATE ComplianceMaster
                    SET
                        ComplianceName = @ComplianceName,
                        ComplianceCode = @ComplianceCode,
                        IsEnabled = @IsEnabled,
                        Description = @Description,
                        ApplicableStates = @ApplicableStates,
                        RuleCount = @RuleCount,
                        Status = @Status,
                        UpdatedBy = @UpdatedBy,
                        UpdatedAt = @UpdatedAt
                    WHERE ComplianceId = @ComplianceId AND CompanyId = @CompanyId AND IsDeleted = 0";

                var parameters = new
                {
                    ComplianceId = id,
                    model.ComplianceName,
                    model.ComplianceCode,
                    model.IsEnabled,
                    model.Description,
                    model.ApplicableStates,
                    model.RuleCount,
                    model.Status,
                    model.UpdatedBy,
                    UpdatedAt = model.UpdatedAt ?? DateTime.UtcNow,
                    model.CompanyId
                };

                return await connection.ExecuteAsync(sql, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] UpdateComplianceAsync failed: {ex.Message}");
                throw;
            }
        }

        public async Task<int> DeleteComplianceAsync(int complianceId, int updatedBy, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = @"
                    UPDATE ComplianceMaster
                    SET IsDeleted = 1,
                        UpdatedBy = @UpdatedBy,
                        UpdatedAt = @UpdatedAt
                    WHERE ComplianceId = @ComplianceId AND CompanyId = @CompanyId AND IsDeleted = 0";

                return await connection.ExecuteAsync(sql, new
                {
                    ComplianceId = complianceId,
                    UpdatedBy = updatedBy,
                    UpdatedAt = DateTime.UtcNow,
                    CompanyId = companyId
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] DeleteComplianceAsync failed: {ex.Message}");
                throw;
            }
        }

        public async Task<ComplianceMaster?> GetComplianceByIdAsync(int complianceId, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = @"
                    SELECT *
                    FROM ComplianceMaster
                    WHERE ComplianceId = @ComplianceId AND CompanyId = @CompanyId AND IsDeleted = 0";

                return await connection.QueryFirstOrDefaultAsync<ComplianceMaster>(sql, new
                {
                    ComplianceId = complianceId,
                    CompanyId = companyId
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetComplianceByIdAsync failed: {ex.Message}");
                throw;
            }
        }

        public async Task<IEnumerable<ComplianceMaster>> GetAllCompliancesAsync(int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = @"
                    SELECT *
                    FROM ComplianceMaster
                    WHERE CompanyId = @CompanyId AND IsDeleted = 0";

                return await connection.QueryAsync<ComplianceMaster>(sql, new { CompanyId = companyId });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetAllCompliancesAsync failed: {ex.Message}");
                throw;
            }
        }
    }
}
