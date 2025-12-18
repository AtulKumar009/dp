using HIT.BLL.Interfaces.Policy.Compliance;
using HIT.Common.DTOs.Policy.Compliance;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComplianceController : ControllerBase
    {
        private readonly IComplianceService _complianceService;

        public ComplianceController(IComplianceService complianceService)
        {
            _complianceService = complianceService;
        }
        [HttpPost("create")]
        public async Task<IActionResult> CreateCompliance([FromBody] ComplianceRequestDTO request)
        {
            try
            {
                var result = await _complianceService.CreateComplianceAsync(request);

                return Ok(new
                {
                    message = "Compliance created successfully",
                    data = result
                });
            }
            catch (InvalidOperationException ex)
            {
                // e.g., "Compliance with this code already exists."
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (ArgumentException ex)
            {
                // Validation errors
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                // Any unexpected errors
                return StatusCode(500, new
                {
                    message = "An unexpected error occurred.",
                    detail = ex.Message
                });
            }
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateCompliance(int id, [FromBody] ComplianceRequestDTO request)
        {
            try
            {
                var result = await _complianceService.UpdateComplianceAsync(id, request);

                return Ok(new
                {
                    message = "Compliance updated successfully",
                    data = result
                });
            }
            catch (InvalidOperationException ex)
            {
                // e.g., Compliance not found or unique constraint violation
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (ArgumentException ex)
            {
                // Validation errors
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                // Any unexpected errors
                return StatusCode(500, new
                {
                    message = "An unexpected error occurred.",
                    detail = ex.Message
                });
            }
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteCompliance(int id)
        {
            var result = await _complianceService.DeleteComplianceAsync(id);

            return result switch
            {
                -99 => BadRequest(new { message = "Invalid Compliance ID" }),
                -1 => NotFound(new { message = "Compliance not found" }),
                0 => Conflict(new { message = "Compliance already deleted" }),
                1 => Ok(new { message = "Compliance deleted successfully" }),
                _ => StatusCode(500, new { message = "Unexpected error occurred" })
            };
        }
        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> GetComplianceById(int id)
        {
            try
            {
                var result = await _complianceService.GetComplianceByIdAsync(id);

                if (result == null)
                    return NotFound(new { message = "Compliance not found" });

                return Ok(result);
            }
            catch (Exception ex)
            {
                // Return exact exception message for debugging
                return StatusCode(500, new
                {
                    message = "Failed to fetch compliance.",
                    detail = ex.Message
                });
            }
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> GetAllCompliances()
        {
            try
            {
                var result = await _complianceService.GetAllCompliancesAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                // Return detailed error for debugging
                return StatusCode(500, new
                {
                    message = "Failed to fetch compliances.",
                    detail = ex.Message
                });
            }
        }
    }
}
