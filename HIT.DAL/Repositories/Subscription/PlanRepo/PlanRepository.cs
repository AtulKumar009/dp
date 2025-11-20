using Dapper;
using DocumentFormat.OpenXml.Spreadsheet;
using HIT.DAL.db;
using HIT.DAL.Exceptions;
using HIT.DAL.Interfaces.Subscription;
using HIT.DAL.Models.Subscription;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Subscription.PlanRepo
{
    public class PlanRepository : BaseRepository, IPlanRepository
    {
        private readonly ILogger<PlanRepository> _logger;

        public PlanRepository(ILogger<PlanRepository> logger)
        {
            _logger = logger;
        }

        private async Task<T> WithConnectionAsync<T>(Func<IDbConnection, Task<T>> operation)
        {
            using var connection = DbContextHelper.GetConnection();
            connection.Open();
            return await operation(connection);
        }
        // ===== GET PLANS BY COMPANY =====
        public async Task<List<Plan>> GetPlansByCompanyAsync(int? companyId)
        {
            try
            {
                return await WithConnectionAsync(async connection =>
                {
                    const string planSql = @"
                SELECT PlanId, PlanName, Description, DurationDays, ModuleIds, IsActive, 
                       IsTrial, IsCustomPlan, BillingCycle, AutoRenew, CompanyId, 
                       CreatedAt, CreatedBy, UpdatedAt, UpdatedBy
                FROM Plans
                WHERE CompanyId = @CompanyId OR CompanyId IS NULL
                ORDER BY CreatedAt DESC";

                    var plans = (await connection.QueryAsync(planSql, new { CompanyId = companyId }))
                        .Select(row => new Plan
                        {
                            PlanId = row.PlanId,
                            PlanName = row.PlanName,
                            Description = row.Description,
                            DurationDays = row.DurationDays,
                            IsActive = row.IsActive,
                            IsTrial = row.IsTrial,
                            IsCustomPlan = row.IsCustomPlan,
                            BillingCycle = (BillingCycle)row.BillingCycle,
                            AutoRenew = row.AutoRenew,
                            CompanyId = row.CompanyId,
                            CreatedAt = row.CreatedAt,
                            CreatedBy = row.CreatedBy,
                            UpdatedAt = row.UpdatedAt,
                            UpdatedBy = row.UpdatedBy,

                            // 🔥 FIX APPLIED HERE
                            ModuleIds = new List<int>(), // placeholder → will be filled below

                            EmployeePricingTiers = new List<EmployeePricingTier>()
                        })
                        .ToList();

                    foreach (var plan in plans)
                    {
                        const string tierSql = @"
                    SELECT TierId, TierName, MinEmployees, MaxEmployees, MonthlyPrice
                    FROM EmployeePricingTiers
                    WHERE PlanId = @PlanId
                    ORDER BY TierId";

                        var tiers = (await connection.QueryAsync<EmployeePricingTier>(
                            tierSql,
                            new { PlanId = plan.PlanId }
                        )).ToList();

                        plan.EmployeePricingTiers = tiers;

                        // Load modules correctly 🔥
                        plan.ModuleIds = await GetModuleIdsForPlanAsync(connection, plan.PlanId);
                    }

                    return plans;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching plans for company {CompanyId}", companyId);
                throw new PlanCreationException("Failed to load company plans.", ex);
            }
        }
        // ===== CREATE PLAN =====
        public async Task<Plan> CreatePlanAsync(Plan plan)
        {
            if (plan == null)
                throw new ArgumentNullException(nameof(plan));

            try
            {
                return await WithConnectionAsync(async connection =>
                {
                    // Insert the plan first
                    var planParams = new DynamicParameters();
                    planParams.Add("@PlanName", plan.PlanName);
                    planParams.Add("@Description", plan.Description ?? (object)DBNull.Value);
                    planParams.Add("@DurationDays", plan.DurationDays);
                    planParams.Add("@IsActive", plan.IsActive);
                    planParams.Add("@IsTrial", plan.IsTrial);
                    planParams.Add("@IsCustomPlan", plan.IsCustomPlan);
                    planParams.Add("@QuarterlyDiscountPercent", plan.QuarterlyDiscountPercent);
                    planParams.Add("@AnnualDiscountPercent", plan.AnnualDiscountPercent);
                    planParams.Add("@ModuleIds", plan.ModuleIds);
                    planParams.Add("@BillingCycle", (int)plan.BillingCycle);
                    planParams.Add("@AutoRenew", plan.AutoRenew);
                    planParams.Add("@CompanyId", plan.CompanyId);
                    planParams.Add("@CreatedBy", plan.CreatedBy);
                    planParams.Add("@CreatedAt", DateTime.UtcNow);

                    const string planSql = @"
                INSERT INTO Plans
                (PlanName, Description, DurationDays, IsActive, IsTrial, IsCustomPlan,QuarterlyDiscountPercent,AnnualDiscountPercent, BillingCycle,ModuleIds, AutoRenew, CompanyId, CreatedBy, CreatedAt)
                VALUES
                (@PlanName, @Description, @DurationDays, @IsActive, @IsTrial, @IsCustomPlan, @QuarterlyDiscountPercent , @AnnualDiscountPercent  ,@ModuleIds , @BillingCycle, @AutoRenew, @CompanyId, @CreatedBy, @CreatedAt);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

                    var newPlanId = await connection.QuerySingleAsync<int>(planSql, planParams);
                    plan.PlanId = newPlanId;
                    plan.CreatedAt = DateTime.UtcNow;

                    // Insert EmployeePricingTiers
                    if (plan.EmployeePricingTiers?.Any() == true)
                    {
                        const string tierSql = @"
                    INSERT INTO EmployeePricingTiers
                    (PlanId, TierName, MinEmployees, MaxEmployees, MonthlyPrice, CreatedAt, CreatedBy)
                    VALUES (@PlanId, @TierName, @MinEmployees, @MaxEmployees, @MonthlyPrice, @CreatedAt, @CreatedBy);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        var tiersWithId = new List<EmployeePricingTier>();
                        foreach (var tier in plan.EmployeePricingTiers)
                        {
                            var tierId = await connection.QuerySingleAsync<int>(tierSql, new
                            {
                                PlanId = newPlanId,
                                TierName = tier.TierName,
                                MinEmployees = tier.MinEmployees,
                                MaxEmployees = tier.MaxEmployees,
                                MonthlyPrice = tier.MonthlyPrice,
                                CreatedAt = DateTime.UtcNow,
                                CreatedBy = plan.CreatedBy ?? (object)DBNull.Value
                            });

                            tier.TierId = tierId;
                            tiersWithId.Add(tier);
                        }

                        plan.EmployeePricingTiers = tiersWithId;
                    }

                    // Assign modules
                    if (plan.ModuleIds?.Any() == true)
                        await AssignModulesToPlanAsync(connection, newPlanId, plan.ModuleIds);

                    return plan;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating plan '{PlanName}'", plan.PlanName);
                throw new PlanCreationException("Failed to create plan.", ex);
            }
        }

        // ===== GET ALL PLANS =====
        public async Task<List<Plan>> GetAllPlansAsync()
        {
            try
            {
                return await WithConnectionAsync(async connection =>
                {
                    const string sql = @"
                SELECT PlanId, PlanName, Description, QuarterlyDiscountPercent, AnnualDiscountPercent,
                       EmployeePricingTiersJson, DurationDays, IsActive, IsTrial, IsCustomPlan,
                       BillingCycle, AutoRenew, CompanyId, CreatedAt, CreatedBy, UpdatedAt, UpdatedBy
                FROM Plans
                ORDER BY CreatedAt DESC";

                    var plans = (await connection.QueryAsync(sql))
                        .Select(row => new Plan
                        {
                            PlanId = row.PlanId,
                            PlanName = row.PlanName,
                            Description = row.Description,
                            QuarterlyDiscountPercent = row.QuarterlyDiscountPercent,
                            AnnualDiscountPercent = row.AnnualDiscountPercent,
                            DurationDays = row.DurationDays,
                            IsActive = row.IsActive,
                            IsTrial = row.IsTrial,
                            IsCustomPlan = row.IsCustomPlan,
                            BillingCycle = (BillingCycle)row.BillingCycle,
                            AutoRenew = row.AutoRenew,
                            CompanyId = row.CompanyId,
                            CreatedAt = row.CreatedAt,
                            CreatedBy = row.CreatedBy,
                            UpdatedAt = row.UpdatedAt,
                            UpdatedBy = row.UpdatedBy,
                            EmployeePricingTiers = string.IsNullOrWhiteSpace(row.EmployeePricingTiersJson)
                                ? new List<EmployeePricingTier>()
                                : JsonSerializer.Deserialize<List<EmployeePricingTier>>(row.EmployeePricingTiersJson),
                            ModuleIds = new List<int>() // FIXED 🟢
                        }).ToList();

                    foreach (var plan in plans)
                        plan.ModuleIds = await GetModuleIdsForPlanAsync(connection, plan.PlanId);

                    return plans;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching plans");
                throw new PlanCreationException("Failed to load plans.", ex);
            }
        }
        // ===== UPDATE PLAN =====
        public async Task<Plan> UpdatePlanAsync(Plan plan, int planId)
        {
            if (plan == null)
                throw new ArgumentNullException(nameof(plan));
            if (planId <= 0)
                throw new ArgumentException("Invalid PlanId");

            try
            {
                return await WithConnectionAsync(async connection =>
                {
                    var param = new DynamicParameters();
                    param.Add("@PlanId", planId);
                    param.Add("@PlanName", plan.PlanName);
                    param.Add("@Description", plan.Description ?? (object)DBNull.Value);
                    param.Add("@QuarterlyDiscountPercent", plan.QuarterlyDiscountPercent);
                    param.Add("@AnnualDiscountPercent", plan.AnnualDiscountPercent);
                    param.Add("@EmployeePricingTiersJson", JsonSerializer.Serialize(plan.EmployeePricingTiers ?? new()));
                    param.Add("@DurationDays", plan.DurationDays);
                    param.Add("@IsActive", plan.IsActive);
                    param.Add("@IsTrial", plan.IsTrial);
                    param.Add("@IsCustomPlan", plan.IsCustomPlan);
                    param.Add("@BillingCycle", (int)plan.BillingCycle);
                    param.Add("@AutoRenew", plan.AutoRenew);
                    param.Add("@CompanyId", plan.CompanyId);
                    param.Add("@UpdatedBy", plan.UpdatedBy ?? (object)DBNull.Value);
                    param.Add("@UpdatedAt", DateTime.UtcNow);

                    const string sql = @"
                UPDATE Plans SET
                    PlanName=@PlanName, Description=@Description,
                    QuarterlyDiscountPercent=@QuarterlyDiscountPercent,
                    AnnualDiscountPercent=@AnnualDiscountPercent,
                    EmployeePricingTiersJson=@EmployeePricingTiersJson,
                    DurationDays=@DurationDays, IsActive=@IsActive,
                    IsTrial=@IsTrial, IsCustomPlan=@IsCustomPlan,
                    BillingCycle=@BillingCycle, AutoRenew=@AutoRenew,
                    CompanyId=@CompanyId, UpdatedBy=@UpdatedBy, UpdatedAt=@UpdatedAt
                WHERE PlanId=@PlanId";

                    var rows = await connection.ExecuteAsync(sql, param);

                    if (rows == 0)
                        throw new PlanCreationException($"Plan {planId} not found.");

                    await UpdatePlanModulesAsync(connection, planId, plan.ModuleIds);

                    var updated = await GetPlanByIdAsync(connection, planId);
                    updated.ModuleIds = await GetModuleIdsForPlanAsync(connection, planId);

                    return updated;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating plan {PlanId}", planId);
                throw new PlanCreationException("Failed to update plan.", ex);
            }
        }

        // ===== PRIVATE HELPERS =====GetPlansByCompanyAsync
        private async Task<Plan> GetPlanByIdAsync(IDbConnection connection, int planId)
        {
            const string sql = @"
                SELECT PlanId, PlanName, Description, QuarterlyDiscountPercent, AnnualDiscountPercent,
                       EmployeePricingTiersJson, DurationDays, IsActive, IsTrial, IsCustomPlan,
                       BillingCycle, AutoRenew, CompanyId, CreatedAt, CreatedBy, UpdatedAt, UpdatedBy
                FROM Plans WHERE PlanId = @PlanId";

            var row = await connection.QuerySingleOrDefaultAsync(sql, new { PlanId = planId });
            if (row == null) throw new PlanCreationException($"Plan {planId} not found.");

            return new Plan
            {
                PlanId = row.PlanId,
                PlanName = row.PlanName,
                Description = row.Description,
                QuarterlyDiscountPercent = row.QuarterlyDiscountPercent,
                AnnualDiscountPercent = row.AnnualDiscountPercent,
                DurationDays = row.DurationDays,
                IsActive = row.IsActive,
                IsTrial = row.IsTrial,
                IsCustomPlan = row.IsCustomPlan,
                BillingCycle = (BillingCycle)row.BillingCycle,
                AutoRenew = row.AutoRenew,
                CompanyId = row.CompanyId,
                CreatedAt = row.CreatedAt,
                CreatedBy = row.CreatedBy,
                UpdatedAt = row.UpdatedAt,
                UpdatedBy = row.UpdatedBy,
                EmployeePricingTiers = string.IsNullOrEmpty(row.EmployeePricingTiersJson)
                    ? new List<EmployeePricingTier>()
                    : JsonSerializer.Deserialize<List<EmployeePricingTier>>(row.EmployeePricingTiersJson)
            };
        }

        private async Task<List<int>> GetModuleIdsForPlanAsync(IDbConnection connection, int planId)
        {
            const string sql = "SELECT ModuleId FROM PlanModules WHERE PlanId = @PlanId";
            var ids = await connection.QueryAsync<int>(sql, new { PlanId = planId });
            return ids.ToList();
        }

        private async Task AssignModulesToPlanAsync(IDbConnection connection, int planId, List<int> moduleIds)
        {
            if (moduleIds == null || !moduleIds.Any()) return;

            const string sql = "INSERT INTO PlanModules (PlanId, ModuleId) VALUES (@PlanId, @ModuleId)";
            var parameters = moduleIds.Select(id => new { PlanId = planId, ModuleId = id });
            await connection.ExecuteAsync(sql, parameters);
        }

        private async Task UpdatePlanModulesAsync(IDbConnection connection, int planId, List<int> moduleIds)
        {
            await connection.ExecuteAsync("DELETE FROM PlanModules WHERE PlanId = @PlanId", new { PlanId = planId });
            if (moduleIds?.Any() == true)
                await AssignModulesToPlanAsync(connection, planId, moduleIds);
        }
    }
}
