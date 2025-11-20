using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Subscription;
using HIT.DAL.Models.Subscription;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Subscription.Payment
{
    public class PaymentRepository : BaseRepository, IPaymentRepository
    {
        private readonly ILogger<PaymentRepository> _logger;

        public PaymentRepository(ILogger<PaymentRepository> logger)
        {
            _logger = logger;
        }

        private async Task<T> WithConnectionAsync<T>(Func<IDbConnection, Task<T>> operation)
        {
            using var connection = DbContextHelper.GetConnection();
            connection.Open();
            return await operation(connection);
        }

        // ===== CREATE =====
        public async Task<PaymentModel> CreatePaymentAsync(PaymentModel payment)
        {
            if (payment == null)
                throw new ArgumentNullException(nameof(payment));

            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@SubscriptionId", payment.SubscriptionId);
                    parameters.Add("@CompanyId", payment.CompanyId);
                    parameters.Add("@UserId", payment.UserId);
                    parameters.Add("@Amount", payment.Amount);
                    parameters.Add("@Currency", payment.Currency ?? "USD");
                    parameters.Add("@PaymentMethod", payment.PaymentMethod ?? "Stripe");
                    parameters.Add("@PaymentStatusId", payment.PaymentStatusId);
                    parameters.Add("@PaymentDate", payment.PaymentDate);
                    parameters.Add("@TransactionId", payment.TransactionId ?? (object)DBNull.Value);
                    parameters.Add("@PaymentIntentId", payment.PaymentIntentId ?? (object)DBNull.Value);
                    parameters.Add("@Notes", payment.Notes ?? (object)DBNull.Value);
                    parameters.Add("@IsRefunded", payment.IsRefunded);
                    parameters.Add("@RefundDate", payment.RefundDate);

                    const string sql = @"
                        INSERT INTO Payments 
                        (SubscriptionId, CompanyId, UserId, Amount, Currency, PaymentMethod, 
                         PaymentStatusId, PaymentDate, TransactionId, PaymentIntentId, 
                         Notes, IsRefunded, RefundDate)
                        VALUES 
                        (@SubscriptionId, @CompanyId, @UserId, @Amount, @Currency, @PaymentMethod, 
                         @PaymentStatusId, @PaymentDate, @TransactionId, @PaymentIntentId, 
                         @Notes, @IsRefunded, @RefundDate);
                        SELECT CAST(SCOPE_IDENTITY() AS INT);";

                    var newId = await conn.QuerySingleAsync<int>(sql, parameters);
                    payment.PaymentId = newId;
                    return payment;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Failed to create payment for subscription {SubscriptionId}.", payment.SubscriptionId);
                throw;
            }
        }

        // ===== GET BY ID =====
        public async Task<PaymentModel?> GetPaymentByIdAsync(int paymentId)
        {
            const string sql = @"
                SELECT PaymentId, SubscriptionId, CompanyId, UserId, Amount, Currency,
                       PaymentMethod, PaymentStatusId, PaymentDate, TransactionId, 
                       PaymentIntentId, Notes, IsRefunded, RefundDate
                FROM Payments 
                WHERE PaymentId = @PaymentId";

            return await QuerySingleOrDefaultAsync(sql, new { PaymentId = paymentId });
        }

        // ===== GET BY PAYMENT INTENT (Stripe Integration) =====
        public async Task<PaymentModel?> GetPaymentByIntentIdAsync(string paymentIntentId)
        {
            const string sql = @"
                SELECT PaymentId, SubscriptionId, CompanyId, UserId, Amount, Currency,
                       PaymentMethod, PaymentStatusId, PaymentDate, TransactionId, 
                       PaymentIntentId, Notes, IsRefunded, RefundDate
                FROM Payments 
                WHERE PaymentIntentId = @PaymentIntentId";

            return await QuerySingleOrDefaultAsync(sql, new { PaymentIntentId = paymentIntentId });
        }

        // ===== GET BY SUBSCRIPTION =====
        public async Task<List<PaymentModel>> GetPaymentsBySubscriptionIdAsync(int subscriptionId)
        {
            const string sql = @"
                SELECT PaymentId, SubscriptionId, CompanyId, UserId, Amount, Currency,
                       PaymentMethod, PaymentStatusId, PaymentDate, TransactionId, 
                       PaymentIntentId, Notes, IsRefunded, RefundDate
                FROM Payments 
                WHERE SubscriptionId = @SubscriptionId
                ORDER BY PaymentDate DESC";

            return await QueryListAsync(sql, new { SubscriptionId = subscriptionId });
        }

        // ===== UPDATE PAYMENT STATUS ONLY (Stripe Webhook Driven) =====
        public async Task UpdatePaymentStatusAsync(string paymentIntentId, int newStatusId, string? transactionId = null)
        {
            const string sql = @"
                UPDATE Payments 
                SET PaymentStatusId = @PaymentStatusId,
                    TransactionId = COALESCE(@TransactionId, TransactionId),
                    PaymentDate = GETUTCDATE()
                WHERE PaymentIntentId = @PaymentIntentId";

            await ExecuteAsync(sql, new
            {
                PaymentStatusId = newStatusId,
                TransactionId = transactionId,
                PaymentIntentId = paymentIntentId
            });
        }

        // ===== FULL UPDATE (Manual/Admin Update) =====
        public async Task<PaymentModel> UpdatePaymentAsync(PaymentModel payment)
        {
            if (payment.PaymentId <= 0)
                throw new ArgumentException("Invalid PaymentId", nameof(payment.PaymentId));

            const string sql = @"
                UPDATE Payments 
                SET SubscriptionId = @SubscriptionId,
                    CompanyId = @CompanyId,
                    UserId = @UserId,
                    Amount = @Amount,
                    Currency = @Currency,
                    PaymentMethod = @PaymentMethod,
                    PaymentStatusId = @PaymentStatusId,
                    PaymentDate = @PaymentDate,
                    TransactionId = @TransactionId,
                    PaymentIntentId = @PaymentIntentId,
                    Notes = @Notes,
                    IsRefunded = @IsRefunded,
                    RefundDate = @RefundDate
                WHERE PaymentId = @PaymentId";

            await ExecuteAsync(sql, payment);
            return await GetPaymentByIdAsync(payment.PaymentId)
                ?? throw new InvalidOperationException("Payment updated but not found on reload.");
        }

        #region Private Helpers
        private async Task<PaymentModel?> QuerySingleOrDefaultAsync(string sql, object param)
        {
            return await WithConnectionAsync(conn => conn.QuerySingleOrDefaultAsync<PaymentModel>(sql, param));
        }

        private async Task<List<PaymentModel>> QueryListAsync(string sql, object param)
        {
            return await WithConnectionAsync(async conn =>
            {
                var result = await conn.QueryAsync<PaymentModel>(sql, param);
                return result.ToList();
            });
        }

        private async Task<int> ExecuteAsync(string sql, object param)
        {
            return await WithConnectionAsync(conn => conn.ExecuteAsync(sql, param));
        }
        #endregion
    }
}
