using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Policy.Compliance;
using HIT.DAL.Models.Policy.Compliance;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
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
                var parameters = new DynamicParameters();

                parameters.Add("@ComplianceName", model.ComplianceName);
                parameters.Add("@ComplianceCode", model.ComplianceCode);
                parameters.Add("@IsEnabled", model.IsEnabled);
                parameters.Add("@Description", model.Description);
                parameters.Add("@CreatedBy", model.CreatedBy);
                parameters.Add("@Status", model.Status);
                parameters.Add("@ApplicableStates", model.ApplicableStates);
                parameters.Add("@RuleCount", model.RuleCount);

                // ✅ Add OUTPUT parameter
                parameters.Add("@NewComplianceId", dbType: DbType.Int32, direction: ParameterDirection.Output);

                await connection.ExecuteAsync("InsertComplianceMaster", parameters, commandType: CommandType.StoredProcedure);

                // ✅ Return the output value
                return parameters.Get<int>("@NewComplianceId");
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
                var parameters = new DynamicParameters();
                parameters.Add("@ComplianceId", id);
                parameters.Add("@ComplianceName", model.ComplianceName);
                parameters.Add("@ComplianceCode", model.ComplianceCode);
                parameters.Add("@IsEnabled", model.IsEnabled);
                parameters.Add("@Description", model.Description);
                parameters.Add("@ApplicableStates", model.ApplicableStates);
                parameters.Add("@RuleCount", model.RuleCount);
                parameters.Add("@UpdatedBy", model.UpdatedBy); 
                parameters.Add("@UpdatedDate", DateTime.Now); 
                parameters.Add("@Status", model.Status);

                return await connection.ExecuteAsync("USP_UpdateComplianceMaster", parameters, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] UpdateComplianceAsync failed: {ex.Message}");
                throw;
            }
        }

        public async Task<int> DeleteComplianceAsync(int complianceId, string updatedBy)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();

                parameters.Add("@ComplianceId", complianceId);
                parameters.Add("@UpdatedBy", updatedBy);
                parameters.Add("@ResultCode", dbType: DbType.Int32, direction: ParameterDirection.Output);

                await connection.ExecuteAsync("USP_DeleteCompliance", parameters, commandType: CommandType.StoredProcedure);

                return parameters.Get<int>("@ResultCode");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] DeleteComplianceAsync failed: {ex.Message}");
                throw;
            }
        }

        public async Task<ComplianceMaster?> GetComplianceByIdAsync(int complianceId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@ComplianceId", complianceId);

                return await connection.QueryFirstOrDefaultAsync<ComplianceMaster>(
                    "USP_GetComplianceById",
                    parameters,
                    commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetComplianceByIdAsync failed: {ex.Message}");
                throw;
            }
        }
        public async Task<IEnumerable<ComplianceMaster>> GetAllCompliancesAsync()
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var result = await connection.QueryAsync<ComplianceMaster>(
                    "USP_GetAllCompliances",
                    commandType: CommandType.StoredProcedure);

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetAllCompliancesAsync failed: {ex.Message}");
                throw;
            }
        }


    }
}
