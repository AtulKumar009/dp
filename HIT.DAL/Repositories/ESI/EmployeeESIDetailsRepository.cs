using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.ESI;
using HIT.DAL.Models.ESI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.ESI
{
    public class EmployeeESIDetailsRepository :BaseRepository ,IEmployeeESIDetailsRepository
    {


        public async Task<EmployeeESIDetails?> GetEmployeeESIDetailsByIdAsync(int employeeESIId, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = @"
            SELECT * 
            FROM ESI_EmployeeDetails 
            WHERE EmployeeESIId = @EmployeeESIId AND CompanyId = @CompanyId;
        ";

                return await connection.QueryFirstOrDefaultAsync<EmployeeESIDetails>(sql,
                    new { EmployeeESIId = employeeESIId, CompanyId = companyId });
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetEmployeeESIDetailsByIdAsync failed: " + ex.Message);
                throw;
            }
        }



        public async Task<List<EmployeeESIDetails>> GetAllEmployeeESIDetailsAsync(int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = @"
            SELECT * 
            FROM ESI_EmployeeDetails 
            WHERE CompanyId = @CompanyId;
        ";

                var result = await connection.QueryAsync<EmployeeESIDetails>(sql, new { CompanyId = companyId });
                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetAllEmployeeESIDetailsAsync failed: " + ex.Message);
                throw;
            }
        }

        public async Task<int> CreateEmployeeESIDetails(EmployeeESIDetails employeeESIDetails)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();

                parameters.Add("@CompanyId", employeeESIDetails.CompanyId);
                parameters.Add("@EmployeeId", employeeESIDetails.EmployeeId);
                parameters.Add("@ESINumber", employeeESIDetails.ESINumber);
                parameters.Add("@IsApplicable", employeeESIDetails.IsApplicable);
                parameters.Add("@CoverageStartDate", employeeESIDetails.CoverageStartDate);
                parameters.Add("@CoverageEndDate", employeeESIDetails.CoverageEndDate);
                parameters.Add("@CreatedBy", employeeESIDetails.CreatedBy);
                parameters.Add("@CreatedAt", employeeESIDetails.CreatedAt);

                string sql = @"
            INSERT INTO ESI_EmployeeDetails
            (CompanyId, EmployeeId, ESINumber, IsApplicable, CoverageStartDate, CoverageEndDate, CreatedBy, CreatedAt)
            VALUES
            (@CompanyId, @EmployeeId, @ESINumber, @IsApplicable, @CoverageStartDate, @CoverageEndDate, @CreatedBy, @CreatedAt);

            SELECT CAST(SCOPE_IDENTITY() AS INT);
        ";

                return await connection.ExecuteScalarAsync<int>(sql, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CreateEmployeeESIDetails] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<int> UpdateEmployeeESIDetails(EmployeeESIDetails employeeESIDetails)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();

                parameters.Add("@EmployeeESIId", employeeESIDetails.EmployeeESIId);
                parameters.Add("@CompanyId", employeeESIDetails.CompanyId);
                parameters.Add("@EmployeeId", employeeESIDetails.EmployeeId);
                parameters.Add("@ESINumber", employeeESIDetails.ESINumber);
                parameters.Add("@IsApplicable", employeeESIDetails.IsApplicable);
                parameters.Add("@CoverageStartDate", employeeESIDetails.CoverageStartDate);
                parameters.Add("@CoverageEndDate", employeeESIDetails.CoverageEndDate);
                parameters.Add("@UpdatedBy", employeeESIDetails.UpdatedBy);
                parameters.Add("@UpdatedAt", employeeESIDetails.UpdatedAt);

                string sql = @"
            UPDATE ESI_EmployeeDetails
            SET
                CompanyId = @CompanyId,
                EmployeeId = @EmployeeId,
                ESINumber = @ESINumber,
                IsApplicable = @IsApplicable,
                CoverageStartDate = @CoverageStartDate,
                CoverageEndDate = @CoverageEndDate,
                UpdatedBy = @UpdatedBy,
                UpdatedAt = @UpdatedAt
            WHERE EmployeeESIId = @EmployeeESIId;
        ";

                return await connection.ExecuteAsync(sql, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UpdateEmployeeESIDetails] ERROR: {ex.Message}");
                throw;
            }
        }
        public async Task<EmployeeESIDetails?> GetEmployeeESIDetailsByEmployeeIdAsync(int employeeId, int companyId)
        {
            using var conn = DbContextHelper.GetConnection();
            var query = "SELECT * FROM ESI_EmployeeDetails WHERE EmployeeId = @EmployeeId AND CompanyId = @CompanyId";
            return await conn.QueryFirstOrDefaultAsync<EmployeeESIDetails>(query, new { EmployeeId = employeeId, CompanyId = companyId });
        }
    }
}
