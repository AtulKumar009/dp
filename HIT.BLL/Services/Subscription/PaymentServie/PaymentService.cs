using HIT.BLL.Interfaces.StatusMaster;
using HIT.BLL.Interfaces.Subscription.PaymentServie;
using HIT.BLL.Interfaces.SubscriptionService;
using HIT.Common.DTOs.StatusMaster;
using HIT.Common.DTOs.Subscription.PaymentModel;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces;
using HIT.DAL.Interfaces.Subscription;
using HIT.DAL.Models.Subscription;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Subscription.PaymentServie
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly IStatusMasterService _statusMasterService;
        private readonly IUserSubscriptionService _userSubscriptionService;
        private readonly ILogger<PaymentService> _logger;
        private readonly IConfiguration _configuration;
        private readonly IUserRepository _userRepository;

        public PaymentService(
            IPaymentRepository paymentRepository,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper,
            IStatusMasterService statusMasterService,
            IUserSubscriptionService userSubscriptionService,
            ILogger<PaymentService> logger,
            IConfiguration configuration,
            IUserRepository userRepository
            )
        {
            _paymentRepository = paymentRepository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
            _statusMasterService = statusMasterService;
            _userSubscriptionService = userSubscriptionService;
            _logger = logger;
            _configuration = configuration;
            _userRepository = userRepository;

            // Initialize Stripe
            var stripeSecretKey = configuration["Stripe:SecretKey"];
            if (string.IsNullOrEmpty(stripeSecretKey))
            {
                _logger.LogError("Stripe Secret Key is missing in configuration!");
                throw new InvalidOperationException("Stripe Secret Key is not configured.");
            }

            StripeConfiguration.ApiKey = stripeSecretKey;
            _logger.LogInformation("Stripe API key set successfully.");
        }

        // ====== 1️⃣ Initiate Payment ======
        public async Task<PaymentResponse> CreatePaymentAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();
                _logger.LogInformation("Starting payment creation for UserId: {UserId}, CompanyId: {CompanyId}", userId, companyId);

                // 1️⃣ Get active subscription
                var subscriptions = await _userSubscriptionService.GetSubscriptionsByUserIdAsync(userId);
                _logger.LogInformation("Fetched {Count} subscriptions for user {UserId}", subscriptions.Count, userId);

                var activeSubscription = subscriptions.FirstOrDefault(s => s.IsActive);
                if (activeSubscription == null)
                {
                    _logger.LogWarning("No active subscription found for user {UserId}", userId);
                    throw new InvalidOperationException("No active subscription found for the user.");
                }
                _logger.LogInformation("Active subscription found: {SubscriptionId}", activeSubscription.SubscriptionId);

                // 2️⃣ Status = Pending
                int paymentStatusId = await GetStatusIdAsync(companyId, "Pending");
                _logger.LogInformation("Pending payment status ID: {PaymentStatusId}", paymentStatusId);

                // 3️⃣ Stripe PaymentIntent
                var options = new PaymentIntentCreateOptions
                {
                    Amount = (long)(activeSubscription.FinalAmount * 100), // smallest currency unit
                    Currency = activeSubscription.Currency.ToLower(),
                    PaymentMethodTypes = new List<string> { "card" },
                    Metadata = new Dictionary<string, string>
            {
                { "UserId", userId.ToString() },
                { "SubscriptionId", activeSubscription.SubscriptionId.ToString() }
            }
                };

                var service = new PaymentIntentService();
                var paymentIntent = await service.CreateAsync(options);
                _logger.LogInformation("Stripe PaymentIntent created: {PaymentIntentId}", paymentIntent.Id);

                // 4️⃣ Save Payment record (status = Pending)
                var payment = new PaymentModel
                {
                    SubscriptionId = activeSubscription.SubscriptionId,
                    CompanyId = companyId,
                    UserId = userId,
                    Amount = activeSubscription.FinalAmount,
                    Currency = activeSubscription.Currency,
                    PaymentMethod = "Stripe",
                    PaymentStatusId = paymentStatusId,
                    PaymentDate = DateTime.UtcNow,
                    TransactionId = paymentIntent.Id,
                    PaymentIntentId = paymentIntent.Id,
                    IsRefunded = false
                };

                var savedPayment = await _paymentRepository.CreatePaymentAsync(payment);
                _logger.LogInformation("Payment saved with PaymentId: {PaymentId}", savedPayment.PaymentId);

                // 5️⃣ Return DTO with client secret
                _logger.LogInformation("Returning PaymentResponse with ClientSecret for PaymentId: {PaymentId}", savedPayment.PaymentId);

                return new PaymentResponse
                {
                    PaymentId = savedPayment.PaymentId,
                    SubscriptionId = savedPayment.SubscriptionId,
                    CompanyId = savedPayment.CompanyId,
                    UserId = savedPayment.UserId,
                    Amount = savedPayment.Amount,
                    PaymentMethod = savedPayment.PaymentMethod,
                    PaymentStatusId = savedPayment.PaymentStatusId,
                    PaymentDate = savedPayment.PaymentDate,
                    TransactionId = savedPayment.TransactionId,
                    Currency = savedPayment.Currency,
                    PaymentIntentId = savedPayment.PaymentIntentId,
                    IsRefunded = savedPayment.IsRefunded,
                    ClientSecret = paymentIntent.ClientSecret
                };
            }
            catch (StripeException ex)
            {
                _logger.LogError(ex, "Stripe error during payment creation for user {UserId}", GetCurrentUserId());
                throw new InvalidOperationException($"Payment initiation failed: {ex.Message}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during payment creation for user {UserId}", GetCurrentUserId());
                throw;
            }
        }

        // ====== 2️⃣ Confirm Payment (Webhook or frontend call) ======
        public async Task<PaymentResponse> ConfirmPaymentAsync(string paymentIdentifier)
        {
            try
            {
                _logger.LogInformation("🔹 Starting payment confirmation for PaymentIdentifier: {PaymentIdentifier}", paymentIdentifier);
                System.Diagnostics.Debug.WriteLine($"[DEBUG] ConfirmPaymentAsync started for PaymentIdentifier: {paymentIdentifier}");

                PaymentModel payment;

                // ✅ Determine if identifier is internal PaymentId or Stripe PaymentIntentId
                if (int.TryParse(paymentIdentifier, out int paymentId))
                {
                    payment = await _paymentRepository.GetPaymentByIdAsync(paymentId)
                              ?? throw new InvalidOperationException($"Payment not found for PaymentId: {paymentId}");
                }
                else
                {
                    payment = await _paymentRepository.GetPaymentByIntentIdAsync(paymentIdentifier)
                              ?? throw new InvalidOperationException($"Payment not found for PaymentIntentId: {paymentIdentifier}");
                }

                _logger.LogInformation("✅ Payment record found: PaymentId {PaymentId}, UserId {UserId}", payment.PaymentId, payment.UserId);
                System.Diagnostics.Debug.WriteLine($"[DEBUG] Payment found: PaymentId {payment.PaymentId}, UserId {payment.UserId}");

                // ===== Stripe PaymentIntent retrieval =====
                var service = new PaymentIntentService();
                var intent = await service.GetAsync(payment.PaymentIntentId);
                _logger.LogInformation("Stripe PaymentIntent retrieved with status: {Status}", intent.Status);
                System.Diagnostics.Debug.WriteLine($"[DEBUG] Stripe PaymentIntent status: {intent.Status}");

                // ✅ Confirm only if not succeeded
                if (intent.Status != "succeeded" && intent.Status != "requires_capture")
                {
                    var confirmOptions = new PaymentIntentConfirmOptions
                    {
                        PaymentMethod = "pm_card_visa" // Stripe test card
                    };
                    intent = await service.ConfirmAsync(payment.PaymentIntentId, confirmOptions);

                    _logger.LogInformation("PaymentIntent confirmed. New status: {Status}", intent.Status);
                    System.Diagnostics.Debug.WriteLine($"[DEBUG] PaymentIntent confirmed: {intent.Status}");
                }

                // ===== Map Stripe status to internal status =====
                string stripeStatus = intent.Status;
                int newStatusId = stripeStatus switch
                {
                    "succeeded" => await GetStatusIdAsync(payment.CompanyId, "Completed"),
                    "requires_payment_method" => await GetStatusIdAsync(payment.CompanyId, "Failed"),
                    _ => await GetStatusIdAsync(payment.CompanyId, "Pending")
                };

                _logger.LogInformation("Mapped Stripe status '{StripeStatus}' to StatusId {StatusId}", stripeStatus, newStatusId);
                System.Diagnostics.Debug.WriteLine($"[DEBUG] Stripe status mapped to StatusId: {newStatusId}");

                // ===== Update Payment record =====
                payment.PaymentStatusId = newStatusId;
                payment.TransactionId = intent.Id;
                payment.PaymentDate = DateTime.UtcNow;

                var updatedPayment = await _paymentRepository.UpdatePaymentAsync(payment);

                _logger.LogInformation("Payment updated: PaymentId {PaymentId}, StatusId {StatusId}", updatedPayment.PaymentId, updatedPayment.PaymentStatusId);
                System.Diagnostics.Debug.WriteLine($"[DEBUG] Payment updated: PaymentId {updatedPayment.PaymentId}, StatusId {updatedPayment.PaymentStatusId}");

                // ===== Update user trial if payment succeeded =====
                if (stripeStatus == "succeeded")
                {
                    try
                    {
                        _logger.LogInformation("Updating user trial for UserId {UserId}, SubscriptionId {SubscriptionId}", payment.UserId, payment.SubscriptionId);
                        var updatedTrial = await _userRepository.UpdateUserTrialAsync(
                            payment.UserId,
                            payment.SubscriptionId,
                            updatedPayment.PaymentDate
                        );

                        _logger.LogInformation("User trial updated successfully: TrialId {TrialId}, Start {TrialStart}, End {TrialEnd}",
                            updatedTrial.TrialId, updatedTrial.TrialStart, updatedTrial.TrialEnd);
                    }
                    catch (Exception trialEx)
                    {
                        _logger.LogError(trialEx, "Failed to update user trial for UserId {UserId}", payment.UserId);
                    }
                }

                // ===== Return full PaymentResponse including ClientSecret =====
                return new PaymentResponse
                {
                    PaymentId = updatedPayment.PaymentId,
                    SubscriptionId = updatedPayment.SubscriptionId,
                    CompanyId = updatedPayment.CompanyId,
                    UserId = updatedPayment.UserId,
                    Amount = updatedPayment.Amount,
                    PaymentMethod = updatedPayment.PaymentMethod,
                    PaymentStatusId = updatedPayment.PaymentStatusId,
                    PaymentDate = updatedPayment.PaymentDate,
                    TransactionId = updatedPayment.TransactionId,
                    Currency = updatedPayment.Currency,
                    PaymentIntentId = updatedPayment.PaymentIntentId,
                    IsRefunded = updatedPayment.IsRefunded,
                    ClientSecret = intent.ClientSecret ?? string.Empty, // Pass ClientSecret to frontend if available
                };
            }
            catch (StripeException ex)
            {
                _logger.LogError(ex, "Stripe error during payment confirmation for PaymentIdentifier: {PaymentIdentifier}", paymentIdentifier);
                throw new InvalidOperationException($"Payment confirmation failed: {ex.Message}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during payment confirmation for PaymentIdentifier: {PaymentIdentifier}", paymentIdentifier);
                throw;
            }
        }


        public async Task<PaymentResponse?> GetPaymentByIdAsync(int paymentId)
        {
            try
            {
                var payment = await _paymentRepository.GetPaymentByIdAsync(paymentId);
                if (payment == null) return null;

                return MapToResponse(payment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching payment by ID {PaymentId}", paymentId);
                throw;
            }
        }

        // ===== Get Payments By Subscription ID =====
        public async Task<List<PaymentResponse>> GetPaymentsBySubscriptionIdAsync(int subscriptionId)
        {
            try
            {
                var payments = await _paymentRepository.GetPaymentsBySubscriptionIdAsync(subscriptionId);
                return payments.Select(p => MapToResponse(p)).ToList(); // explicit lambda fixes CS0411
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching payments for subscription {SubscriptionId}", subscriptionId);
                throw;
            }
        }

        // ===== Get Payment By PaymentIntentId =====
        public async Task<PaymentResponse?> GetPaymentByIntentIdAsync(string paymentIntentId)
        {
            try
            {
                var payment = await _paymentRepository.GetPaymentByIntentIdAsync(paymentIntentId);
                if (payment == null) return null;

                return MapToResponse(payment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching payment by PaymentIntentId {PaymentIntentId}", paymentIntentId);
                throw;
            }
        }

        // ===== Update Payment Status =====
        public async Task<PaymentResponse> UpdatePaymentStatusAsync(string paymentIntentId, int newStatusId, string? transactionId = null)
        {
            try
            {
                // 1️⃣ Get existing payment
                var payment = await _paymentRepository.GetPaymentByIntentIdAsync(paymentIntentId)
                              ?? throw new InvalidOperationException("Payment not found.");

                // 2️⃣ Update properties
                payment.PaymentStatusId = newStatusId;
                if (!string.IsNullOrEmpty(transactionId))
                    payment.TransactionId = transactionId;
                payment.PaymentDate = DateTime.UtcNow;

                // 3️⃣ Save changes
                var updatedPayment = await _paymentRepository.UpdatePaymentAsync(payment);

                return MapToResponse(updatedPayment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating payment status for PaymentIntentId {PaymentIntentId}", paymentIntentId);
                throw;
            }
        }


        private PaymentResponse MapToResponse(PaymentModel payment, string? clientSecret = null)
        {
            return new PaymentResponse
            {
                PaymentId = payment.PaymentId,
                SubscriptionId = payment.SubscriptionId,
                CompanyId = payment.CompanyId,
                UserId = payment.UserId,
                Amount = payment.Amount,
                PaymentMethod = payment.PaymentMethod,
                PaymentStatusId = payment.PaymentStatusId,
                PaymentStatus = payment.PaymentStatus,
                PaymentDate = payment.PaymentDate,
                TransactionId = payment.TransactionId,
                Currency = payment.Currency,
                PaymentIntentId = payment.PaymentIntentId,
                IsRefunded = payment.IsRefunded,
                RefundDate = payment.RefundDate,
                ClientSecret = clientSecret
            };
        }
        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company context missing");
            return companyId.Value;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                throw new UnauthorizedAccessException("User ID not found in token or invalid.");
            return userId;
        }

        private async Task<int> GetStatusIdAsync(int companyId, string statusName)
        {
            try
            {
                var statuses = await _statusMasterService.GetAllStatusByAsync();
                var status = statuses.FirstOrDefault(s =>
                    s.StatusName.Equals(statusName, StringComparison.OrdinalIgnoreCase));

                if (status != null)
                    return status.StatusId;

                // 🔹 Status not found, create dynamically
                var request = new StatusMasterRequest
                {
                    StatusName = statusName,
                    StatusCode = statusName.Length >= 3
                        ? statusName.Substring(0, 3).ToUpper()
                        : statusName.ToUpper(), // fallback for short names
                    IsActive = true
                };

                var createdStatus = await _statusMasterService.CreateStatusAsync(request);

                return createdStatus.StatusId;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while getting or creating status '{StatusName}' for CompanyId {CompanyId}", statusName, companyId);
                throw new InvalidOperationException($"Failed to get or create status '{statusName}' for company {companyId}.", ex);
            }
        }
    }
}
