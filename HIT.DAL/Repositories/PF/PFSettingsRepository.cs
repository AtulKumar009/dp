using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.PF;
using HIT.DAL.Models.OD;
using HIT.DAL.Models.PF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.PF
{
    public class PFSettingsRepository :BaseRepository , IPFSettingsRepository
    {

        public async Task<PFSettings?> GetPFSettingsByIdAsync(int PFSettingsId, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                String sql = @"
                 SELECT * FROM PFSettings WHERE PFSettingsId=@PFSettingsId AND  CompanyId = @CompanyId

                ";

                return await connection.QueryFirstOrDefaultAsync<PFSettings>(
       sql,
       new { PFSettingsId = PFSettingsId, CompanyId = companyId }
   );

            }
            catch(Exception ex) 
            {
                Console.WriteLine("[Error] PFSettings.GetPFSettingsByIdAsync failed" + ex.Message);
                throw;


            }
        }
        public async Task<List<PFSettings>> GetAllPFSettingsAsync(int companyId)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();
                var query = "SELECT * FROM  PFSettings WHERE CompanyId = @CompanyId  ";
                var result = await conn.QueryAsync<PFSettings>(query, new { CompanyId = companyId });
                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetAllPFSettingsyAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<int> CreatePFSettingsAsync(PFSettings createPf)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();

                parameters.Add("@CompanyId", createPf.CompanyId);
                parameters.Add("@IsPfEnabled", createPf.IsPfEnabled);
                parameters.Add("@CalculationType", createPf.CalculationType);
                parameters.Add("@Percentage", createPf.Percentage);
                parameters.Add("@FixedAmount", createPf.FixedAmount);
                parameters.Add("@AppliesOn", createPf.AppliesOn);
                parameters.Add("@CustomFormula", createPf.CustomFormula);
                parameters.Add("@EmployeeShare", createPf.EmployeeShare);
                parameters.Add("@EmployerShare", createPf.EmployerShare);
                parameters.Add("@WageLimit", createPf.WageLimit);
                parameters.Add("@IsRestrictedToWageLimit", createPf.IsRestrictedToWageLimit);
                parameters.Add("@MinServiceMonths", createPf.MinServiceMonths);
                parameters.Add("@RoundingMethod", createPf.RoundingMethod);
                parameters.Add("@EffectiveFrom", createPf.EffectiveFrom);
                parameters.Add("@EffectiveTo", createPf.EffectiveTo);
                parameters.Add("@IsActive", createPf.IsActive);
                parameters.Add("@CreatedBy", createPf.CreatedBy);
                parameters.Add("@CreatedAt", createPf.CreatedAt);
               

                var sql = @"
            INSERT INTO PFSettings
            (CompanyId, IsPfEnabled, CalculationType, Percentage, FixedAmount, AppliesOn, CustomFormula, 
             EmployeeShare, EmployerShare, WageLimit, IsRestrictedToWageLimit, MinServiceMonths, RoundingMethod,
             EffectiveFrom, EffectiveTo, IsActive, CreatedBy, CreatedAt)
            VALUES
            (@CompanyId, @IsPfEnabled, @CalculationType, @Percentage, @FixedAmount, @AppliesOn, @CustomFormula,
             @EmployeeShare, @EmployerShare, @WageLimit, @IsRestrictedToWageLimit, @MinServiceMonths, @RoundingMethod,
             @EffectiveFrom, @EffectiveTo, @IsActive, @CreatedBy, @CreatedAt);

            SELECT CAST(SCOPE_IDENTITY() as int);
        ";


                return await conn.ExecuteScalarAsync<int>(sql, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CreatePFSettingsAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<int> UpdatePFSettingsAsync(PFSettings updatePf)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();

                parameters.Add("@PFSettingsId", updatePf.PFSettingsId);
                parameters.Add("@CompanyId", updatePf.CompanyId);
                parameters.Add("@IsPfEnabled", updatePf.IsPfEnabled);
                parameters.Add("@CalculationType", updatePf.CalculationType);
                parameters.Add("@Percentage", updatePf.Percentage);
                parameters.Add("@FixedAmount", updatePf.FixedAmount);
                parameters.Add("@AppliesOn", updatePf.AppliesOn);
                parameters.Add("@CustomFormula", updatePf.CustomFormula);
                parameters.Add("@EmployeeShare", updatePf.EmployeeShare);
                parameters.Add("@EmployerShare", updatePf.EmployerShare);
                parameters.Add("@WageLimit", updatePf.WageLimit);
                parameters.Add("@IsRestrictedToWageLimit", updatePf.IsRestrictedToWageLimit);
                parameters.Add("@MinServiceMonths", updatePf.MinServiceMonths);
                parameters.Add("@RoundingMethod", updatePf.RoundingMethod);
                parameters.Add("@EffectiveFrom", updatePf.EffectiveFrom);
                parameters.Add("@EffectiveTo", updatePf.EffectiveTo);
                parameters.Add("@IsActive", updatePf.IsActive);
                parameters.Add("@UpdatedBy", updatePf.UpdatedBy);
                parameters.Add("@UpdatedAt", updatePf.UpdatedAt);

                var sql = @"
            UPDATE PFSettings
            SET 
                IsPfEnabled = @IsPfEnabled,
                CalculationType = @CalculationType,
                Percentage = @Percentage,
                FixedAmount = @FixedAmount,
                AppliesOn = @AppliesOn,
                CustomFormula = @CustomFormula,
                EmployeeShare = @EmployeeShare,
                EmployerShare = @EmployerShare,
                WageLimit = @WageLimit,
                IsRestrictedToWageLimit = @IsRestrictedToWageLimit,
                MinServiceMonths = @MinServiceMonths,
                RoundingMethod = @RoundingMethod,
                EffectiveFrom = @EffectiveFrom,
                EffectiveTo = @EffectiveTo,
                IsActive = @IsActive,
                UpdatedBy = @UpdatedBy,
                UpdatedAt = @UpdatedAt
            WHERE PFSettingsId = @PFSettingsId 
              AND CompanyId = @CompanyId;
        ";

                return await conn.ExecuteAsync(sql, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UpdatePFSettingsAsync] ERROR: {ex.Message}");
                throw;
            }
        }


        public async Task<PFSettings?> GetActiveSettingsAsync(int companyId, DateTime payrollMonth)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();

                var sql = @"
            SELECT TOP 1 *
            FROM PFSettings
            WHERE CompanyId = @CompanyId
              AND IsPfEnabled = 1
              AND IsActive = 1
              AND EffectiveFrom <= @PayrollMonth
              AND (
                    EffectiveTo IS NULL
                    OR EffectiveTo >= @PayrollMonth
                  )
            ORDER BY EffectiveFrom DESC;
        ";

                var result = await conn.QueryFirstOrDefaultAsync<PFSettings>(
                    sql,
                    new { CompanyId = companyId, PayrollMonth = payrollMonth }
                );

                return result;
            }
            catch (Exception ex)
            {
                // Logging for context and troubleshooting
                Console.WriteLine($"[GetActiveSettingsAsync] ERROR: {ex.Message} | companyId={companyId}, payrollMonth={payrollMonth:yyyy-MM-dd}");
                throw new Exception($"Error in GetActiveSettingsAsync for companyId={companyId}, payrollMonth={payrollMonth:yyyy-MM-dd}: {ex.Message}", ex);
            }
        }

    }
}
