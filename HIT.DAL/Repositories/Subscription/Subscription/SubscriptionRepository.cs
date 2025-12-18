using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Subscription;
using HIT.DAL.Models;
using HIT.DAL.Models.Subscription;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Subscription.SubscriptionRepo
{
    public class SubscriptionRepository : BaseRepository, ISubscriptionRepository
    {
        private readonly ILogger<SubscriptionRepository> _logger;

        public SubscriptionRepository(ILogger<SubscriptionRepository> logger)
        {
            _logger = logger;
        }

        private async Task<T> WithConnectionAsync<T>(Func<IDbConnection, Task<T>> operation)
        {
            using var connection = DbContextHelper.GetConnection();
            connection.Open();
            try
            {
                return await operation(connection);
            }
            finally
            {
                // auto-dispose
            }
        }

        // ===== CREATE =====
        public async Task<SubscriptionModel> CreateSubscriptionAsync(SubscriptionModel subscription)
        {
            if (subscription == null)
                throw new ArgumentNullException(nameof(subscription));

            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserId", subscription.UserId);
                    parameters.Add("@PlanId", subscription.PlanId);
                    parameters.Add("@CompanyId", subscription.CompanyId);
                    parameters.Add("@StartDate", subscription.StartDate);
                    parameters.Add("@EndDate", subscription.EndDate);
                    parameters.Add("@IsActive", subscription.IsActive);
                    parameters.Add("@IsTrial", subscription.IsTrial);
                    parameters.Add("@IsOneTimePayment", subscription.IsOneTimePayment);
                    parameters.Add("@ActiveModuleIds", JsonSerializer.Serialize(subscription.ActiveModuleIds));
                    parameters.Add("@EmployeeCount", subscription.EmployeeCount);
                    parameters.Add("@BaseAmount", subscription.BaseAmount);
                    parameters.Add("@DiscountApplied", subscription.DiscountApplied);
                    parameters.Add("@Currency", subscription.Currency);
                    parameters.Add("@FinalAmount", subscription.FinalAmount);
                    parameters.Add("@CreatedBy", subscription.CreatedBy);
                    parameters.Add("@CreatedAt", subscription.CreatedAt);
                    parameters.Add("@BillingCycle", (int)subscription.BillingCycle);
                    const string sql = @"
                        INSERT INTO Subscription 
                        (UserId, PlanId, CompanyId, StartDate, EndDate, IsActive, IsTrial, 
                         IsOneTimePayment,ActiveModuleIds, EmployeeCount,Currency, BaseAmount, DiscountApplied, FinalAmount, 
                         BillingCycle, CreatedAt,CreatedBy)
                        VALUES 
                        (@UserId, @PlanId, @CompanyId, @StartDate, @EndDate, @IsActive, @IsTrial, 
                         @IsOneTimePayment,@ActiveModuleIds, @EmployeeCount,  @Currency,@BaseAmount, @DiscountApplied, @FinalAmount, 
                         @BillingCycle, @CreatedAt,@CreatedBy);
                        SELECT CAST(SCOPE_IDENTITY() AS INT);";


                    var newId = await conn.QuerySingleAsync<int>(sql, parameters);

                    var created = new SubscriptionModel
                    {
                        SubscriptionId = newId,
                        UserId = subscription.UserId,
                        PlanId = subscription.PlanId,
                        CompanyId = subscription.CompanyId,
                        StartDate = subscription.StartDate,
                        EndDate = subscription.EndDate,
                        IsOneTimePayment = subscription.IsOneTimePayment,
                        IsActive = subscription.IsActive,
                        IsTrial = subscription.IsTrial,
                        EmployeeCount = subscription.EmployeeCount,
                        BaseAmount = subscription.BaseAmount,
                        Currency = subscription.Currency,
                        DiscountApplied = subscription.DiscountApplied,
                        FinalAmount = subscription.FinalAmount,
                        BillingCycle = subscription.BillingCycle,
                        ActiveModuleIds = await GetActiveModuleIdsForPlanAsync(conn, subscription.PlanId),
                        CreatedBy = subscription.CreatedBy,
                        CreatedAt = DateTime.UtcNow
                    };

                    return created;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create subscription for user {UserId}, plan {PlanId}.",
                    subscription.UserId, subscription.PlanId);
                throw;
            }
        }

        // ===============================
        // GET SUBSCRIPTION BY ID
        // ===============================
        public async Task<SubscriptionModel?> GetSubscriptionByIdAsync(int subscriptionId)
        {
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    const string sql = @"
                SELECT SubscriptionId, UserId, PlanId, CompanyId, StartDate, EndDate,
                       IsActive, IsTrial, IsOneTimePayment, Currency, EmployeeCount, BaseAmount, 
                       DiscountApplied, FinalAmount, BillingCycle, CreatedBy, CreatedAt, UpdatedBy, UpdatedAt,
                       ActiveModuleIds AS ActiveModuleIdsRaw
                FROM Subscription 
                WHERE SubscriptionId = @SubscriptionId;";

                    var sub = await conn.QuerySingleOrDefaultAsync<SubscriptionModel>(sql, new { SubscriptionId = subscriptionId });

                    if (sub != null)
                        sub.ActiveModuleIds = DeserializeModuleIds(sub.ActiveModuleIdsRaw);

                    return sub;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve subscription {SubscriptionId}.", subscriptionId);
                throw;
            }
        }
        // ===============================
        // GET ALL SUBSCRIPTIONS FOR USER
        // ===============================
        public async Task<List<SubscriptionModel>> GetSubscriptionsByUserIdAsync(int userId)
        {
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    const string sql = @"
                SELECT *,
                       ActiveModuleIds AS ActiveModuleIdsRaw
                FROM Subscription
                WHERE UserId = @UserId
                ORDER BY StartDate DESC;";

                    var subscriptions = (await conn.QueryAsync<SubscriptionModel>(sql, new { UserId = userId }))
                                        .ToList();

                    foreach (var sub in subscriptions)
                        sub.ActiveModuleIds = DeserializeModuleIds(sub.ActiveModuleIdsRaw);

                    return subscriptions;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve subscriptions for user {UserId}.", userId);
                throw;
            }
        }
        // ===== UPDATE =====
        public async Task<SubscriptionModel> UpdateSubscriptionAsync(SubscriptionModel subscription)
        {
            if (subscription == null)
                throw new ArgumentNullException(nameof(subscription));
            if (subscription.SubscriptionId <= 0)
                throw new ArgumentException("SubscriptionId must be valid.", nameof(subscription));

            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@SubscriptionId", subscription.SubscriptionId);
                    parameters.Add("@UserId", subscription.UserId);
                    parameters.Add("@PlanId", subscription.PlanId);
                    parameters.Add("@CompanyId", subscription.CompanyId);
                    parameters.Add("@StartDate", subscription.StartDate);
                    parameters.Add("@EndDate", subscription.EndDate);
                    parameters.Add("@IsActive", subscription.IsActive);
                    parameters.Add("@IsOneTimePayment", subscription.IsOneTimePayment);
                    parameters.Add("@IsTrial", subscription.IsTrial);
                    parameters.Add("@Currency", subscription.Currency);
                    parameters.Add("@EmployeeCount", subscription.EmployeeCount);
                    parameters.Add("@BaseAmount", subscription.BaseAmount);
                    parameters.Add("@DiscountApplied", subscription.DiscountApplied);
                    parameters.Add("@FinalAmount", subscription.FinalAmount);
                    parameters.Add("@BillingCycle", subscription.BillingCycle.ToString());

                    const string sql = @"
                        UPDATE Subscriptions 
                        SET UserId = @UserId,
                            PlanId = @PlanId,
                            CompanyId = @CompanyId,
                            StartDate = @StartDate,
                            EndDate = @EndDate,
                            IsActive = @IsActive,
                            IsTrial = @IsTrial,
                            IsOneTimePayment = @IsOneTimePayment,
                            EmployeeCount = @EmployeeCount,
                            BaseAmount = @BaseAmount,
                           Currency= @Currency,
                            DiscountApplied = @DiscountApplied,
                            FinalAmount = @FinalAmount,
                            BillingCycle = @BillingCycle,
                            UpdatedBy = @UpdatedBy,
                            UpdatedAt = @UpdatedAt
                        WHERE SubscriptionId = @SubscriptionId";

                    var rowsAffected = await conn.ExecuteAsync(sql, parameters);
                    if (rowsAffected == 0)
                        throw new KeyNotFoundException($"Subscription with ID {subscription.SubscriptionId} not found.");

                    var updated = await GetSubscriptionByIdAsync(subscription.SubscriptionId);
                    return updated ?? throw new InvalidOperationException("Subscription updated but not found on reload.");
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update subscription {SubscriptionId}.", subscription.SubscriptionId);
                throw;
            }
        }
        // ===============================
        // GET ACTIVE SUBSCRIPTION FOR USER
        // ===============================
        public async Task<SubscriptionModel?> GetActiveSubscriptionByUserIdAsync(int userId)
        {
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    const string sql = @"
                SELECT TOP 1 
                    SubscriptionId, UserId, PlanId, CompanyId, StartDate, EndDate,
                    IsActive, IsTrial, IsOneTimePayment, Currency, EmployeeCount, BaseAmount,
                    DiscountApplied, FinalAmount, BillingCycle, CreatedBy, CreatedAt, UpdatedBy, UpdatedAt,
                    ActiveModuleIds AS ActiveModuleIdsRaw
                FROM Subscription
                WHERE UserId = @UserId
                  AND IsActive = 1
                  AND EndDate > GETUTCDATE()
                ORDER BY EndDate DESC;";

                    var sub = await conn.QueryFirstOrDefaultAsync<SubscriptionModel>(sql, new { UserId = userId });

                    if (sub != null)
                        sub.ActiveModuleIds = DeserializeModuleIds(sub.ActiveModuleIdsRaw);

                    return sub;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Repository error while getting active subscription for user {UserId}.", userId);
                throw;
            }
        }

        private List<int> DeserializeModuleIds(string raw)
        {
            if (string.IsNullOrEmpty(raw))
                return new List<int>();

            try
            {
                return JsonSerializer.Deserialize<List<int>>(raw) ?? new List<int>();
            }
            catch
            {
                // fallback for comma-separated format
                return raw.Split(',', StringSplitOptions.RemoveEmptyEntries)
                          .Select(s => int.TryParse(s, out var id) ? id : 0)
                          .Where(id => id > 0)
                          .ToList();
            }
        }


        // ===================================================================
        // GET TRIAL INFO FOR USER
        // ===================================================================
        public async Task<UserTrial?> GetTrialByUserIdAsync(int userId)
        {
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    try
                    {
                        const string sql = @"
                    SELECT TOP 1 *
                    FROM UserTrials
                    WHERE UserId = @UserId
                    ORDER BY TrialEnd DESC;";

                        return await conn.QueryFirstOrDefaultAsync<UserTrial>(
                            sql, new { UserId = userId });
                    }
                    catch (Exception inner)
                    {
                        _logger.LogError(inner,
                            "SQL execution failed while fetching trial info for user {UserId}.",
                            userId);
                        throw;
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Repository error while fetching trial info for user {UserId}.",
                    userId);
                throw;
            }
        }
       
        // ===== PRIVATE HELPER: Get ModuleIds from Plan =====
        private async Task<List<int>> GetActiveModuleIdsForPlanAsync(IDbConnection conn, int planId)
        {
            const string sql = "SELECT ModuleId FROM PlanModules WHERE PlanId = @PlanId";
            var moduleIds = await conn.QueryAsync<int>(sql, new { PlanId = planId });
            return moduleIds.ToList();
        }
    }
}
