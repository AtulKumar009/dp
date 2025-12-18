using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.SalaryStruct;
using HIT.DAL.Models.SalaryStruct;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.SalaryStruct
{
    public class DynamicSalaryRuleRepository : IDynamicSalaryRuleRepository
    {
        private readonly ILogger<DynamicSalaryRuleRepository> _logger;
        public DynamicSalaryRuleRepository(ILogger<DynamicSalaryRuleRepository> logger)
        {
            _logger = logger;
        }

        private async Task<T> WithConnectionAsync<T>(Func<IDbConnection, Task<T>> operation)
        {
            using var conn = DbContextHelper.GetConnection();
            conn.Open();
            return await operation(conn);
        }


        public async Task<int> CreateFullRuleAsync(DynamicComponentSalaryRule rule)
        {
            if (rule == null)
                throw new ArgumentNullException(nameof(rule));

            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    using var transaction = conn.BeginTransaction();

                    try
                    {
                        // Insert Rule
                        string ruleSql = @"
                    INSERT INTO DynamicComponentSalaryRule
                    (
                        CompanyId,
                        ProrateByAttendance,
                        NetSalaryRoundingPolicy,
                        RoundingNearestValue,
                        AllowNegativeSalary,
                        FullMonthDays,
                        MinHoursForFullDay,
                        MinHoursForHalfDay,
                        CreatedAt,
                        CreatedBy
                    )
                    VALUES
                    (
                        @CompanyId,
                        @ProrateByAttendance,
                        @NetSalaryRoundingPolicy,
                        @RoundingNearestValue,
                        @AllowNegativeSalary,
                        @FullMonthDays,
                        @MinHoursForFullDay,
                        @MinHoursForHalfDay,
                        @CreatedAt,
                        @CreatedBy
                    );

                    SELECT CAST(SCOPE_IDENTITY() AS INT);
                ";

                        int ruleId = await conn.ExecuteScalarAsync<int>(ruleSql, rule, transaction);

                        // Insert Components
                        string compSql = @"
                    INSERT INTO SalaryComponentConfig
                    (
                        RuleId,
                        ComponentName,
                        IsAttendanceSensitive,
                        CalculationFormula,
                        CreatedAt
                    )
                    VALUES
                    (
                        @RuleId,
                        @ComponentName,
                        @IsAttendanceSensitive,
                        @CalculationFormula,
                        @CreatedAt
                    );
                ";

                        if (rule.Components != null)
                        {
                            foreach (var comp in rule.Components)
                            {
                                comp.RuleId = ruleId;
                                comp.CreatedAt = DateTime.Now;

                                await conn.ExecuteAsync(compSql, comp, transaction);
                            }
                        }

                        transaction.Commit();
                        return ruleId;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        _logger.LogError(ex, "Error creating DynamicComponentSalaryRule with components");
                        throw;
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DB error in CreateFullRuleAsync");
                throw;
            }
        }

        public async Task<bool> UpdateFullRuleAsync(DynamicComponentSalaryRule rule, List<SalaryComponentConfig> components)
        {
            if (rule == null || rule.Id == null)
                throw new ArgumentException("Invalid rule update request.");

            return await WithConnectionAsync(async conn =>
            {
                using var transaction = conn.BeginTransaction();

                try
                {
                    // 1️⃣ Update rule
                    string ruleUpdateSql = @"
                UPDATE DynamicComponentSalaryRule SET
                    ProrateByAttendance = @ProrateByAttendance,
                    NetSalaryRoundingPolicy = @NetSalaryRoundingPolicy,
                    RoundingNearestValue = @RoundingNearestValue,
                    AllowNegativeSalary = @AllowNegativeSalary,
                    FullMonthDays = @FullMonthDays,
                    MinHoursForFullDay = @MinHoursForFullDay,
                    MinHoursForHalfDay = @MinHoursForHalfDay,
                    UpdatedAt = GETDATE(),
                    UpdatedBy = @UpdatedBy
                WHERE Id = @Id;
            ";

                    int affected = await conn.ExecuteAsync(ruleUpdateSql, rule, transaction);

                    if (affected == 0)
                        throw new Exception("Rule update failed. Rule not found.");

                    // 2️⃣ Delete old components
                    await conn.ExecuteAsync(
                        "DELETE FROM SalaryComponentConfig WHERE RuleId = @Id",
                        new { Id = rule.Id },
                        transaction
                    );

                    // 3️⃣ Insert new components
                    string compSql = @"
                INSERT INTO SalaryComponentConfig
                (
                    RuleId,
                    ComponentName,
                    IsAttendanceSensitive,
                    CalculationFormula,
                    CreatedAt
                )
                VALUES
                (
                    @RuleId,
                    @ComponentName,
                    @IsAttendanceSensitive,
                    @CalculationFormula,
                    GETDATE()
                );
            ";

                    if (components != null && components.Count > 0)
                    {
                        foreach (var comp in components)
                        {
                            comp.RuleId = rule.Id;
                            await conn.ExecuteAsync(compSql, comp, transaction);
                        }
                    }

                    transaction.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError(ex, "Error updating DynamicComponentSalaryRule");
                    throw;
                }
            });
        }
        public async Task<List<DynamicComponentSalaryRule>> GetAllAsync(int companyId)
        {
            return await WithConnectionAsync(async conn =>
            {
                // 1️⃣ Fetch all rules
                var ruleSql = @"
            SELECT *
            FROM DynamicComponentSalaryRule
            WHERE CompanyId = @CompanyId
            ORDER BY Id DESC;
        ";

                var rules = (await conn.QueryAsync<DynamicComponentSalaryRule>(
                    ruleSql, new { CompanyId = companyId }
                )).ToList();

                if (rules.Count == 0)
                    return rules;

                // 2️⃣ Fetch all related components
                var compSql = @"
            SELECT *
            FROM SalaryComponentConfig
            WHERE RuleId IN @RuleIds;
        ";

                var comps = (await conn.QueryAsync<SalaryComponentConfig>(
                    compSql,
new { RuleIds = rules.Select(r => r.Id) }
                )).ToList();

                // 3️⃣ Attach components to each rule
                foreach (var rule in rules)
                {
                    rule.Components = comps
                        .Where(c => c.RuleId == rule.Id)
                        .ToList();
                }

                return rules;
            });
        }
        public async Task<DynamicComponentSalaryRule?> GetByIdAsync(int id, int companyId)
        {
            return await WithConnectionAsync(async conn =>
            {
                // 1️⃣ Fetch rule
                var ruleSql = @"
            SELECT *
            FROM DynamicComponentSalaryRule
            WHERE Id = @Id AND CompanyId = @CompanyId;
        ";

                var rule = await conn.QueryFirstOrDefaultAsync<DynamicComponentSalaryRule>(
                    ruleSql,
                    new { Id = id, CompanyId = companyId }
                );

                if (rule == null)
                    return null;

                // 2️⃣ Fetch related components
                var compSql = @"
            SELECT *
            FROM SalaryComponentConfig
            WHERE RuleId = @RuleId;
        ";

                var comps = (await conn.QueryAsync<SalaryComponentConfig>(
                    compSql,
                    new { RuleId = id }
                )).ToList();

                rule.Components = comps;

                return rule;
            });
        }
    }
}