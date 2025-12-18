using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Policy.Work_Type;
using HIT.DAL.Models.Policy.Work_Type;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Policy.Work_Type
{
    public class EmploymentTypeMasterRepository : IEmploymentTypeMasterRepository
    {

        private readonly ILogger<EmploymentTypeMasterRepository> _logger;

        public EmploymentTypeMasterRepository(ILogger<EmploymentTypeMasterRepository> logger)
        {
            _logger = logger;
        }
        public async Task<int> CreateEmploymentTypeAsync(EmploymentTypeMaster employmentType)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@EmploymentTypeName", employmentType.EmploymentTypeName);
                parameters.Add("@Description", employmentType.Description);
                parameters.Add("@IsActive", employmentType.IsActive);
                parameters.Add("@CreatedBy", employmentType.CreatedBy);
                parameters.Add("@CreatedAt",employmentType.CreatedAt);
                parameters.Add("@CompanyId", employmentType.CompanyId);

                var sql = @"
                    INSERT INTO EmploymentTypeMaster 
                        (EmploymentTypeName, Description, IsActive, CreatedBy, CreatedAt, CompanyId)
                    VALUES 
                        (@EmploymentTypeName, @Description, @IsActive, @CreatedBy, @CreatedAt, @CompanyId);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                return await connection.QuerySingleAsync<int>(sql, parameters);
            }
            catch (Exception ex)
            {
                throw new Exception("Error creating employment type: " + ex.Message, ex);
            }
        }

        public async Task<IEnumerable<EmploymentTypeMaster>> GetAllEmploymentTypesAsync(int companyId)
        {
            _logger.LogInformation("Fetching all employment types for CompanyId={CompanyId}", companyId);

            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = "SELECT * FROM EmploymentTypeMaster WHERE CompanyId = @CompanyId ORDER BY CreatedAt DESC";

                var list = await connection.QueryAsync<EmploymentTypeMaster>(sql, new { CompanyId = companyId });

                int count = list?.AsList().Count ?? 0;
                _logger.LogInformation("Fetched {Count} employment type(s) for CompanyId={CompanyId}", count, companyId);

                return list;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching employment types for CompanyId={CompanyId}", companyId);
                throw new Exception("Error fetching employment types: " + ex.Message, ex);
            }
        }

        public async Task<EmploymentTypeMaster?> GetEmploymentTypeByIdAsync(int id, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = "SELECT * FROM EmploymentTypeMaster WHERE EmploymentTypeId = @Id AND CompanyId = @CompanyId";
                return await connection.QueryFirstOrDefaultAsync<EmploymentTypeMaster>(sql, new { Id = id, CompanyId = companyId });
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching employment type by ID: " + ex.Message, ex);
            }
        }

        public async Task<bool> UpdateEmploymentTypeAsync(EmploymentTypeMaster employmentType)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = @"
                    UPDATE EmploymentTypeMaster
                    SET EmploymentTypeName = @EmploymentTypeName,
                        Description = @Description,
                        IsActive = @IsActive,
                        UpdatedBy = @UpdatedBy,
                        UpdatedAt = @UpdatedAt
                    WHERE EmploymentTypeId = @EmploymentTypeId AND CompanyId = @CompanyId";

                int rows = await connection.ExecuteAsync(sql, employmentType);
                return rows > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating employment type: " + ex.Message, ex);
            }
        }
    }
}
