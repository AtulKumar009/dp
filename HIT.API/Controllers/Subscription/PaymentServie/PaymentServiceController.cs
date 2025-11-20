using HIT.BLL.Interfaces.Subscription.PaymentServie;
using HIT.Common.DTOs.Subscription.PaymentModel;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace HIT.API.Controllers.Subscription.PaymentServie
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentServiceController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly ILogger<PaymentServiceController> _logger; 

        public PaymentServiceController(IPaymentService paymentService, ILogger<PaymentServiceController> logger)
        {
            _paymentService = paymentService;
            _logger = logger;
        }

        // ===== 1️⃣ Initiate Payment =====
        [HttpPost("initiate")]
        public async Task<IActionResult> InitiatePayment()
        {
            try
            {
                var paymentResponse = await _paymentService.CreatePaymentAsync();
                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Payment initiated successfully.",
                    Data = paymentResponse
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    StatusCode = 400,
                    Message = $"Payment initiation failed: {ex.Message}",
                    Data = (object)null
                });
            }
        }
        [HttpPost("confirm/{paymentIdentifier}")]
        public async Task<IActionResult> ConfirmPayment(string paymentIdentifier)
        {
            try
            {
                // ✅ Single call, service handles both PaymentId and PaymentIntentId
                var paymentResponse = await _paymentService.ConfirmPaymentAsync(paymentIdentifier);

                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Payment confirmed successfully.",
                    Data = paymentResponse
                });
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error confirming payment for identifier {PaymentIdentifier}", paymentIdentifier);
                return BadRequest(new
                {
                    StatusCode = 400,
                    Message = $"Payment confirmation failed: {ex.Message}",
                    Data = (object)null
                });
            }
        }

        // ===== 3️⃣ Get Payment By Id =====
        [HttpGet("{paymentId}")]
        public async Task<IActionResult> GetPaymentById(int paymentId)
        {
            try
            {
                var paymentResponse = await _paymentService.GetPaymentByIdAsync(paymentId);
                if (paymentResponse == null)
                    return NotFound(new { StatusCode = 404, Message = "Payment not found", Data = (object)null });

                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Payment retrieved successfully.",
                    Data = paymentResponse
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    StatusCode = 400,
                    Message = $"Error fetching payment: {ex.Message}",
                    Data = (object)null
                });
            }
        }

        // ===== 4️⃣ Get Payments By Subscription =====
        [HttpGet("subscription/{subscriptionId}")]
        public async Task<IActionResult> GetPaymentsBySubscription(int subscriptionId)
        {
            try
            {
                var payments = await _paymentService.GetPaymentsBySubscriptionIdAsync(subscriptionId);
                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Payments retrieved successfully.",
                    Data = payments
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    StatusCode = 400,
                    Message = $"Error fetching payments: {ex.Message}",
                    Data = (object)null
                });
            }
        }
    }
}
