using HIT.BLL.Interfaces.AdvancePay;
using HIT.Common.DTOs.AdvancePay;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.API.Controllers.AdvancePay
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AdvancePaymentController : ControllerBase
    {
        private readonly IAdvancePaymenService _advancePaymenService;

        public AdvancePaymentController(IAdvancePaymenService advancePaymenService)
        {
            _advancePaymenService = advancePaymenService;
        }

        /// <summary>
        /// Create a new advance payment request
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateAdvancePayment([FromBody] AdvancePaymentRequest request)
        {
            if (request == null)
            {
                Console.WriteLine("[DEBUG] CreateAdvancePayment: Request body is null.");
                return BadRequest(new { message = "Advance payment data is required." });
            }

            try
            {
                Console.WriteLine("[DEBUG] CreateAdvancePayment Request:");
                Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(request));

                string submittedBy = User.Identity?.IsAuthenticated == true
                    ? User.FindFirstValue(ClaimTypes.NameIdentifier)
                      ?? User.Identity?.Name
                      ?? User.FindFirstValue(ClaimTypes.Email)
                      ?? "System"
                    : "TestUser";

                Console.WriteLine($"[DEBUG] SubmittedBy resolved as: {submittedBy}");

                var response = await _advancePaymenService.CreateAdvancePaymnetAsync(request);

                Console.WriteLine("[DEBUG] Advance Payment Created Successfully:");
                Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(response));

                return Ok(new
                {
                    status = 201,
                    message = "Advance Payment Applied Successfully",
                    data = response
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] CreateAdvancePayment failed:");
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);
                if (ex.InnerException != null)
                {
                    Console.WriteLine("[INNER EXCEPTION]");
                    Console.WriteLine(ex.InnerException.Message);
                    Console.WriteLine(ex.InnerException.StackTrace);
                }

                return StatusCode(500, new
                {
                    message = "Something went wrong. Please try again later.",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

        /// <summary>
        /// Get all advance payments for an employee
        /// </summary>
        [HttpGet("employee/{employeeId}")]
        public async Task<IActionResult> GetAdvancePaymentsByEmployee(int employeeId)
        {
            if (employeeId <= 0)
                return BadRequest(new { message = "Invalid EmployeeId." });

            try
            {
                var payments = await _advancePaymenService.GetAllAdvancePaymentByEmployeeIdAsync(employeeId);

                if (payments == null || !payments.Any())
                    return NotFound(new { message = "No advance payments found for this employee." });

                return Ok(new
                {
                    status = 200,
                    message = "Advance payments fetched successfully",
                    data = payments
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetAdvancePaymentsByEmployee failed:");
                Console.WriteLine(ex.Message);

                return StatusCode(500, new
                {
                    message = "Something went wrong. Please try again later.",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

        /// <summary>
        /// Get detailed advance payment information including installments
        /// </summary>
        [HttpGet("{advancePaymentId}")]
        public async Task<IActionResult> GetAdvancePaymentDetails(int advancePaymentId)
        {
            try
            {
                var result = await _advancePaymenService.GetAdvancePaymentDetailsAsync(advancePaymentId);
                return Ok(new
                {
                    status = 200,
                    message = "Advance payment details fetched successfully",
                    data = result
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetAdvancePaymentDetails: {ex.Message}");
                return StatusCode(500, new
                {
                    message = "Failed to retrieve advance payment details",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Pay a specific installment (Manual Payment)
        /// </summary>
        [HttpPost("pay-installment")]
        public async Task<IActionResult> PayInstallment([FromBody] PayInstallmentRequest request)
        {
            try
            {
                Console.WriteLine($"[INFO] PayInstallment called for InstallmentId={request.InstallmentId}");

                var result = await _advancePaymenService.PayInstallmentAsync(request);

                return Ok(new
                {
                    status = 200,
                    message = result.Message,
                    data = result
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] PayInstallment: {ex.Message}");
                return StatusCode(500, new
                {
                    message = "Payment processing failed",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Make a payment toward advance (auto-distributes across installments)
        /// </summary>
        [HttpPost("pay-advance")]
        public async Task<IActionResult> PayAdvance([FromBody] PayAdvanceRequest request)
        {
            try
            {
                Console.WriteLine($"[INFO] PayAdvance called for AdvancePaymentId={request.AdvancePaymentId}");

                var result = await _advancePaymenService.PayAdvanceAsync(request);

                return Ok(new
                {
                    status = 200,
                    message = result.Message,
                    data = result
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] PayAdvance: {ex.Message}");
                return StatusCode(500, new
                {
                    message = "Payment processing failed",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Get approvers for a specific advance payment
        /// </summary>
        [HttpGet("{advancePaymentId}/approvers")]
        public async Task<IActionResult> GetApprovers(int advancePaymentId)
        {
            try
            {
                var approvers = await _advancePaymenService.GetApproversByAdvancePaymentIdAsync(advancePaymentId);

                return Ok(new
                {
                    status = 200,
                    message = "Approvers fetched successfully",
                    data = approvers
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetApprovers: {ex.Message}");
                return StatusCode(500, new
                {
                    message = "Failed to retrieve approvers",
                    error = ex.Message
                });
            }
        }
    }
}
