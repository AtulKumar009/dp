using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.PF;
using HIT.DAL.Models.PF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.PF
{
    public class PFEmployeeMappingRepository : BaseRepository, IPFEmployeeMappingRepository
    {
        public async Task<PFEmployeeMapping?> GetPFEmployeeMappingByIdAsync(int PFEmployeeMappingId, int companyId)
        {

            try
            {
                using var connection = DbContextHelper.GetConnection();
                String str = @"
                 SELECT * FROM PFEmployeeMapping WHERE PFEmployeeMappingId = @PFEmployeeMappingId AND CompanyId = @CompanyId
            ";

                return await connection.QueryFirstOrDefaultAsync<PFEmployeeMapping>(str, new { PFEmployeeMappingId = PFEmployeeMappingId, CompanyId = companyId });
            }
            catch (Exception ex)
            {
                Console.WriteLine("[Error] PFEmployeeMapping.GetPFEmployeeMappingByIdAsync failed" + ex.Message);
                throw;


            }
        }
        public async Task<PFEmployeeMapping?> GetPFEmployeeMappingByEmployeeIdAsync(int employeeId, int companyId, DateTime payrollMonth)
        {
            using var conn = DbContextHelper.GetConnection();
            var sql = @"SELECT * FROM PFEmployeeMapping
                WHERE EmployeeId = @EmployeeId
                  AND CompanyId = @CompanyId
                  AND IsOptedOut = 0
                  AND (
                        (YEAR(@PayrollMonth) > YEAR(EffectiveFrom)) 
                        OR (YEAR(@PayrollMonth) = YEAR(EffectiveFrom) AND MONTH(@PayrollMonth) >= MONTH(EffectiveFrom))
                      )
                  AND (
                        EffectiveTo IS NULL 
                        OR (YEAR(@PayrollMonth) < YEAR(EffectiveTo)) 
                        OR (YEAR(@PayrollMonth) = YEAR(EffectiveTo) AND MONTH(@PayrollMonth) <= MONTH(EffectiveTo))
                      )";

            return await conn.QueryFirstOrDefaultAsync<PFEmployeeMapping>(sql, new
            {
                EmployeeId = employeeId,
                CompanyId = companyId,
                PayrollMonth = payrollMonth
            });
        }

        public async Task<List<PFEmployeeMapping>> GetAllPFEmployeeMappingAsync(int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var query = "SELECT * FROM PFEmployeeMapping WHERE CompanyId = @CompanyId";
                var result = await connection.QueryAsync<PFEmployeeMapping>(query, new { CompanyId = companyId });

                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetAllPFEmployeeMappingAsync] ERROR: {ex.Message}");
                throw;
            }
        }
        public async Task<int> CreatePFEmployeeMappingAsync(PFEmployeeMapping createPf)
        {
            if (createPf == null)
                throw new ArgumentNullException(nameof(createPf));

            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();

                parameters.Add("@EmployeeId", createPf.EmployeeId);
                parameters.Add("@IsOptedOut", createPf.IsOptedOut);
                parameters.Add("@CompanyId", createPf.CompanyId);
                parameters.Add("@CreatedBy", string.IsNullOrWhiteSpace(createPf.CreatedBy) ? null : createPf.CreatedBy);
                parameters.Add("@CreatedAt", createPf.CreatedAt);

                // Inside CreatePFEmployeeMappingAsync
                if (!createPf.IsOptedOut)
                {
                    parameters.Add("@PfNumber", string.IsNullOrWhiteSpace(createPf.PfNumber) ? null : createPf.PfNumber);
                    parameters.Add("@PFSettingsId", createPf.PFSettingsId); // just pass null if not set
                    parameters.Add("@OverrideCalculationType", string.IsNullOrWhiteSpace(createPf.OverrideCalculationType) ? null : createPf.OverrideCalculationType);
                    parameters.Add("@OverridePercentage", createPf.OverridePercentage);
                    parameters.Add("@OverrideFixedAmount", createPf.OverrideFixedAmount);
                    parameters.Add("@EffectiveFrom", createPf.EffectiveFrom);
                    parameters.Add("@EffectiveTo", createPf.EffectiveTo);
                }
                else
                {
                    parameters.Add("@PfNumber", null);
                    parameters.Add("@PFSettingsId", null); // use null instead of DBNull.Value
                    parameters.Add("@OverrideCalculationType", null);
                    parameters.Add("@OverridePercentage", null);
                    parameters.Add("@OverrideFixedAmount", null);
                    parameters.Add("@EffectiveFrom", null);
                    parameters.Add("@EffectiveTo", null);
                }

                string sql = @"
            INSERT INTO PFEmployeeMapping
                (EmployeeId, PfNumber, IsOptedOut, PFSettingsId,
                 OverrideCalculationType, OverridePercentage, OverrideFixedAmount,
                 EffectiveFrom, EffectiveTo, CompanyId, CreatedBy, CreatedAt)
            VALUES
                (@EmployeeId, @PfNumber, @IsOptedOut, @PFSettingsId,
                 @OverrideCalculationType, @OverridePercentage, @OverrideFixedAmount,
                 @EffectiveFrom, @EffectiveTo, @CompanyId, @CreatedBy, @CreatedAt);
            SELECT CAST(SCOPE_IDENTITY() AS int);";

                return await connection.QuerySingleAsync<int>(sql, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CreatePFEmployeeMappingAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<int> UpdatePFEmployeeMappingAsync(PFEmployeeMapping updatePf)
        {
            if (updatePf == null)
                throw new ArgumentNullException(nameof(updatePf));

            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();

                parameters.Add("@PFEmployeeMappingId", updatePf.PFEmployeeMappingId);
                parameters.Add("@EmployeeId", updatePf.EmployeeId);
                parameters.Add("@IsOptedOut", updatePf.IsOptedOut);
                parameters.Add("@CompanyId", updatePf.CompanyId);
                parameters.Add("@UpdatedBy", updatePf.UpdatedBy);
                parameters.Add("@UpdatedAt", updatePf.UpdatedAt);

                if (!updatePf.IsOptedOut)
                {
                    parameters.Add("@PfNumber", string.IsNullOrWhiteSpace(updatePf.PfNumber) ? null : updatePf.PfNumber);
                    parameters.Add("@PFSettingsId", updatePf.PFSettingsId); // null safe
                    parameters.Add("@OverrideCalculationType", string.IsNullOrWhiteSpace(updatePf.OverrideCalculationType) ? null : updatePf.OverrideCalculationType);
                    parameters.Add("@OverridePercentage", updatePf.OverridePercentage);
                    parameters.Add("@OverrideFixedAmount", updatePf.OverrideFixedAmount);
                    parameters.Add("@EffectiveFrom", updatePf.EffectiveFrom);
                    parameters.Add("@EffectiveTo", updatePf.EffectiveTo);
                }
                else
                {
                    parameters.Add("@PfNumber", null);
                    parameters.Add("@PFSettingsId", null); // null safe
                    parameters.Add("@OverrideCalculationType", null);
                    parameters.Add("@OverridePercentage", null);
                    parameters.Add("@OverrideFixedAmount", null);
                    parameters.Add("@EffectiveFrom", null);
                    parameters.Add("@EffectiveTo", null);
                }

                var sql = @"
            UPDATE PFEmployeeMapping
            SET 
                EmployeeId = @EmployeeId,
                PfNumber = @PfNumber,
                IsOptedOut = @IsOptedOut,
                PFSettingsId = @PFSettingsId,
                OverrideCalculationType = @OverrideCalculationType,
                OverridePercentage = @OverridePercentage,
                OverrideFixedAmount = @OverrideFixedAmount,
                EffectiveFrom = @EffectiveFrom,
                EffectiveTo = @EffectiveTo,
                CompanyId = @CompanyId,
                UpdatedBy = @UpdatedBy,
                UpdatedAt = @UpdatedAt
            WHERE PFEmployeeMappingId = @PFEmployeeMappingId;";

                return await connection.ExecuteAsync(sql, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UpdatePFEmployeeMappingAsync] ERROR: {ex.Message}");
                throw;
            }
        }



    }
}
