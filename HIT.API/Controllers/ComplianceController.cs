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
            var result = await _complianceService.CreateComplianceAsync(request);
            return Ok(new
            {
                message = "Compliance created successfully",
                data = result
            });
        }
        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateCompliance(int id, [FromBody] ComplianceRequestDTO request)
        {
            var result = await _complianceService.UpdateComplianceAsync(id, request);
            return Ok(new { message = "Compliance updated successfully", data = result });
        }



        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteCompliance(int id, [FromQuery] string updatedBy)
        {
            var result = await _complianceService.DeleteComplianceAsync(id, updatedBy);

            return result switch
            {
                -99 => BadRequest(new { message = "Invalid Compliance ID" }),
                -98 => BadRequest(new { message = "UpdatedBy is required" }),
                -1 => NotFound(new { message = "Compliance not found" }),
                0 => Conflict(new { message = "Compliance already deleted" }),
                1 => Ok(new { message = "Compliance deleted successfully" }),
                _ => StatusCode(500, new { message = "Unexpected error occurred" })
            };
        }
        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> GetComplianceById(int id)
        {
            var result = await _complianceService.GetComplianceByIdAsync(id);

            if (result == null)
                return NotFound(new { message = "Compliance not found" });

            return Ok(result);
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> GetAllCompliances()
        {
            var result = await _complianceService.GetAllCompliancesAsync();

            return Ok(result);
        }


    }
}
