using HIT.BLL.Interfaces.Policy.Compliance;
using HIT.Common.DTOs.Policy.Compliance;
using Microsoft.AspNetCore.Mvc;


namespace HIT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentAdjustmentController : ControllerBase
    {

        private readonly IPaymentAdjustmentService _paymentAdjustmentService;

        public PaymentAdjustmentController(IPaymentAdjustmentService paymentAdjustmentService)
        {
            _paymentAdjustmentService = paymentAdjustmentService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreatePaymentAdjustment([FromBody] PaymentAdjustmentRequest dto)
        {
            if (dto == null)
                return BadRequest("Request body is null.");

            try
            {
                var createdResponse = await _paymentAdjustmentService.CreatePaymentAdjustmentAsync(dto);

                return Ok(new
                {
                    message = "Payment type added successfully",
                    data = createdResponse
                });
            }
            catch (Exception ex)
            {
                // TODO: log exception properly
                return StatusCode(500, new
                {
                    message = "Error creating Payment Adjustment",
                    error = ex.Message
                });
            }
        }
        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdatePaymentAdjustmentAsync(int id, [FromBody] PaymentAdjustmentRequest dto)
        {
            if (dto == null)
                return BadRequest("Invalid request body.");

            try
            {
                var updatedAdjustment = await _paymentAdjustmentService.UpdatePaymentAdjustmentAsync(id, dto);

                if (updatedAdjustment != null)
                {
                    return Ok(new
                    {
                        message = "Payment Adjustment updated successfully.",
                        data = updatedAdjustment
                    });
                }

                // ✅ Add this
                return NotFound($"Payment Adjustment with ID {id} not found.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error updating Payment Adjustment",
                    error = ex.ToString()
                });
            }
        }
        [HttpGet("getAll")]
        public async Task<IActionResult> GetAllPaymentAdjustmentAsync()
        {
            try
            {
                var paymentAdjustments = await _paymentAdjustmentService.GetAllPaymentAdjustmentAsync();

                if (paymentAdjustments == null || !paymentAdjustments.Any())
                {
                    return NotFound(new
                    {
                        Success = false,
                        Message = "No payment adjustments found."
                    });
                }

                return Ok(new
                {
                    Success = true,
                    Message = "Payment adjustments fetched successfully.",
                    Data = paymentAdjustments
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An error occurred while fetching payment adjustments.",
                    Details = ex.Message
                });
            }
        }

        [HttpGet("getById/{id}")]
        public async Task<IActionResult> GetPaymentAdjustmentByIdAsync(int id)
        {
            try
            {
                var paymentAdjustment = await _paymentAdjustmentService.GetPaymentAdjustmentByIdAsync(id);

                if (paymentAdjustment == null)
                {
                    return NotFound(new
                    {
                        Success = false,
                        Message = $"Payment Adjustment with ID {id} not found."
                    });
                }

                return Ok(new
                {
                    Success = true,
                    Message = "Payment adjustment fetched successfully.",
                    Data = paymentAdjustment
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An error occurred while fetching the payment adjustment.",
                    Details = ex.Message
                });
            }
        }

    }
}
