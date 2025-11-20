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
    public class ContributionRuleRepository :BaseRepository ,IContributionRuleRepository
    {


        public async Task<int> CreateContributionRules(ContributionRule contributionRule)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();

                parameters.Add("@ComponentName", contributionRule.ComponentName);
                parameters.Add("@Code", contributionRule.Code);
                parameters.Add("@AccountType", contributionRule.AccountType);
                parameters.Add("@Percentage", contributionRule.Percentage);
                parameters.Add("@IsEmployerShare", contributionRule.IsEmployerShare);
                parameters.Add("@CalculationType", contributionRule.CalculationType);
                parameters.Add("@DependsOnRuleId", contributionRule.DependsOnRuleId);
                parameters.Add("@HasCeiling", contributionRule.HasCeiling);
                parameters.Add("@CeilingAmount", contributionRule.CeilingAmount);
                parameters.Add("@MaxContribution", contributionRule.MaxContribution);
                parameters.Add("@CompanyId", contributionRule.CompanyId);
                parameters.Add("@EffectiveFrom", contributionRule.EffectiveFrom);
                parameters.Add("@EffectiveTo", contributionRule.EffectiveTo);
                parameters.Add("@IsActive", contributionRule.IsActive);
                parameters.Add("@CreatedAt", contributionRule.CreatedAt);
               
                parameters.Add("@CreatedBy", contributionRule.CreatedBy);
              

                string sql = @"
                    INSERT INTO ContributionRule
(ComponentName, Code, AccountType, Percentage, IsEmployerShare, CalculationType, DependsOnRuleId,
 HasCeiling, CeilingAmount, MaxContribution, CompanyId, EffectiveFrom, EffectiveTo, IsActive,
 CreatedAt,  CreatedBy)
OUTPUT INSERTED.ContributionRuleId
VALUES
(@ComponentName, @Code, @AccountType, @Percentage, @IsEmployerShare, @CalculationType, @DependsOnRuleId,
 @HasCeiling, @CeilingAmount, @MaxContribution, @CompanyId, @EffectiveFrom, @EffectiveTo, @IsActive,
 @CreatedAt,@CreatedBy);
                ";

                return await connection.ExecuteScalarAsync<int>(sql, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] ContributionRuleRepository.CreateContributionRules failed: " + ex.Message);
                throw;
            }
        }
        public async Task<ContributionRule?> GetContributionRuleById(int contributionRuleId, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = @"
                    SELECT * FROM ContributionRule
                    WHERE ContributionRuleId = @Id
                      AND CompanyId = @CompanyId
                      AND IsActive = 1";

                return await connection.QueryFirstOrDefaultAsync<ContributionRule>(
                    sql,
                    new { Id = contributionRuleId, CompanyId = companyId }
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] ContributionRuleRepository.GetContributionRuleById failed: " + ex.Message);
                throw;
            }
        }
        public async Task<bool> UpdateContributionRuleAsync(ContributionRule contributionRule)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();

                parameters.Add("@ContributionRuleId", contributionRule.ContributionRuleId);
                parameters.Add("@ComponentName", contributionRule.ComponentName);
                parameters.Add("@Code", contributionRule.Code);
                parameters.Add("@AccountType", contributionRule.AccountType);
                parameters.Add("@Percentage", contributionRule.Percentage);
                parameters.Add("@IsEmployerShare", contributionRule.IsEmployerShare);
                parameters.Add("@CalculationType", contributionRule.CalculationType);
                parameters.Add("@DependsOnRuleId", contributionRule.DependsOnRuleId);
                parameters.Add("@HasCeiling", contributionRule.HasCeiling);
                parameters.Add("@CeilingAmount", contributionRule.CeilingAmount);
                parameters.Add("@MaxContribution", contributionRule.MaxContribution);
                parameters.Add("@CompanyId", contributionRule.CompanyId);
                parameters.Add("@EffectiveFrom", contributionRule.EffectiveFrom);
                parameters.Add("@EffectiveTo", contributionRule.EffectiveTo);
                parameters.Add("@IsActive", contributionRule.IsActive);
                parameters.Add("@UpdatedAt", contributionRule.UpdatedAt ?? DateTime.UtcNow);
                parameters.Add("@UpdatedBy", contributionRule.UpdatedBy);

                string sql = @"
            UPDATE ContributionRule
            SET
                ComponentName = @ComponentName,
                Code = @Code,
                AccountType = @AccountType,
                Percentage = @Percentage,
                IsEmployerShare = @IsEmployerShare,
                CalculationType = @CalculationType,
                DependsOnRuleId = @DependsOnRuleId,
                HasCeiling = @HasCeiling,
                CeilingAmount = @CeilingAmount,
                MaxContribution = @MaxContribution,
                CompanyId = @CompanyId,
                EffectiveFrom = @EffectiveFrom,
                EffectiveTo = @EffectiveTo,
                IsActive = @IsActive,
                UpdatedAt = @UpdatedAt,
                UpdatedBy = @UpdatedBy
            WHERE ContributionRuleId = @ContributionRuleId;
        ";

                int affectedRows = await connection.ExecuteAsync(sql, parameters);
                return affectedRows > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] ContributionRuleRepository.UpdateContributionRuleAsync failed: " + ex.Message);
                throw;
            }
        }

        public async Task<IEnumerable<ContributionRule>> GetAllContributionRulesAsync(int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = @"
                    SELECT * FROM ContributionRule
                    WHERE CompanyId = @CompanyId
                      AND IsActive = 1";

                var result = await connection.QueryAsync<ContributionRule>(
                    sql,
                    new { CompanyId = companyId }
                );

                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] ContributionRuleRepository.GetAllContributionRules failed: " + ex.Message);
                throw;
            }
        }
    }
}
