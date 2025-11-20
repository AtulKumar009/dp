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
    public class ESIRuleRepository : BaseRepository, IESIRuleRepository
    {
        public async Task<ESIRuleMaster?> GetESIRuleById(int RuleId, int companyId)
        {

            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = @"
           SELECT * FROM ESIRuleMaster WHERE RuleId =@RuleId AND CompanyId =@CompanyId
          ";
                return await connection.QueryFirstOrDefaultAsync<ESIRuleMaster>(sql, new { RuleId = RuleId, companyId = companyId });

            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetESIRuleById.GetByIdAsync failed: " + ex.Message);
                throw;
            }


        }
        public async Task<List<ESIRuleMaster>> GetAllESIRules(int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = @"
                   SELECT * FROM ESIRuleMaster WHERE CompanyId = @CompanyId AND IsActive =1
 
                ";
                return (List<ESIRuleMaster>)await connection.QueryAsync<ESIRuleMaster>(sql, new { companyId = companyId });
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetAllESIRules.GetByIdAsync failed: " + ex.Message);
                throw;
            }
        }

        public async Task<int> CreateESIRuleAsync(ESIRuleMaster eSIRuleMaster)
        {


            try
            {

                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();

                parameters.Add("@CompanyId", eSIRuleMaster.CompanyId);
                parameters.Add("@EmployeeContributionRate", eSIRuleMaster.EmployeeContributionRate);
                parameters.Add("@EmployerContributionRate", eSIRuleMaster.EmployerContributionRate);
                parameters.Add("@WageCeiling", eSIRuleMaster.WageCeiling);
                parameters.Add("@DisabledWageCeiling", eSIRuleMaster.DisabledWageCeiling);
                parameters.Add("@DailyWageExemption", eSIRuleMaster.DailyWageExemption);
                parameters.Add("@ESIApplicableComponents", eSIRuleMaster.ESIApplicableComponents);

                parameters.Add("@EffectiveFrom", eSIRuleMaster.EffectiveFrom);
                parameters.Add("@EffectiveTo", eSIRuleMaster.EffectiveTo);
                parameters.Add("@IsActive", eSIRuleMaster.IsActive);
                parameters.Add("@CreatedBy", eSIRuleMaster.CreatedBy);
                parameters.Add("@CreatedAt", eSIRuleMaster.CreatedAt);
                string sql = @"
        INSERT INTO ESIRuleMaster
        (
            CompanyId,
            EmployeeContributionRate,
            EmployerContributionRate,
            WageCeiling,
            DisabledWageCeiling,
            DailyWageExemption,
            ESIApplicableComponents,
            EffectiveFrom,
            EffectiveTo,
            IsActive,
            CreatedBy,
            CreatedAt
        )
        VALUES
        (
            @CompanyId,
            @EmployeeContributionRate,
            @EmployerContributionRate,
            @WageCeiling,
            @DisabledWageCeiling,
            @DailyWageExemption,
            @ESIApplicableComponents,
            @EffectiveFrom,
            @EffectiveTo,
            @IsActive,
            @CreatedBy,
            @CreatedAt
        );

        SELECT CAST(SCOPE_IDENTITY() as int);";

                return await connection.ExecuteScalarAsync<int>(sql, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] CreateESIRuleAsync.GetByIdAsync failed: " + ex.Message);
                throw;
            }


        }

        public async Task<int> UpdateESIRuleAsync(ESIRuleMaster eSIRuleMaster)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();

                parameters.Add("@RuleId", eSIRuleMaster.RuleId);
                parameters.Add("@CompanyId", eSIRuleMaster.CompanyId);
                parameters.Add("@EmployeeContributionRate", eSIRuleMaster.EmployeeContributionRate);
                parameters.Add("@EmployerContributionRate", eSIRuleMaster.EmployerContributionRate);
                parameters.Add("@WageCeiling", eSIRuleMaster.WageCeiling);
                parameters.Add("@DisabledWageCeiling", eSIRuleMaster.DisabledWageCeiling);
                parameters.Add("@DailyWageExemption", eSIRuleMaster.DailyWageExemption);
                parameters.Add("@EffectiveFrom", eSIRuleMaster.EffectiveFrom);
                parameters.Add("@EffectiveTo", eSIRuleMaster.EffectiveTo);
                parameters.Add("@IsActive", eSIRuleMaster.IsActive);
                parameters.Add("@UpdatedBy", eSIRuleMaster.UpdatedBy);
                parameters.Add("@UpdatedAt", eSIRuleMaster.UpdatedAt);

                string sql = @"
            UPDATE ESIRuleMaster
            SET
                CompanyId = @CompanyId,
                EmployeeContributionRate = @EmployeeContributionRate,
                EmployerContributionRate = @EmployerContributionRate,
                WageCeiling = @WageCeiling,
                DisabledWageCeiling = @DisabledWageCeiling,
                DailyWageExemption = @DailyWageExemption,
                EffectiveFrom = @EffectiveFrom,
                EffectiveTo = @EffectiveTo,
                IsActive = @IsActive,
                UpdatedBy = @UpdatedBy,
                UpdatedAt = @UpdatedAt
            WHERE RuleId = @RuleId AND CompanyId = @CompanyId;
        ";

                return await connection.ExecuteAsync(sql, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] UpdateESIRuleAsync failed: " + ex.Message);
                throw;
            }
        }

    }
}
