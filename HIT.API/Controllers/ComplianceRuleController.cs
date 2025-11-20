using HIT.BLL.Interfaces.Policy.Compliance;
using HIT.BLL.Services.Policy.Compliance;
using HIT.Common.DTOs.Policy.Compliance;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComplianceRuleController : ControllerBase
    {
        private readonly IComplianceRuleDetailService _complianceRuleService;

        public ComplianceRuleController(IComplianceRuleDetailService complianceRuleService)
        {
            _complianceRuleService = complianceRuleService;
        }


        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> CreateComplianceRule([FromBody] ComplianceRuleDetailRequestDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _complianceRuleService.CreateComplianceRuleAsync(model);
                return Ok(result); // Returns ComplianceRuleDetailResponseDto
            }
            catch (Exception ex)
            {
                // Log this in a real app
                return StatusCode(500, $"An error occurred while creating compliance rule detail: {ex.Message}");
            }
        }
        [HttpPatch("update/{id}")]
        public async Task<IActionResult> UpdateComplianceRuleAsync(int id, [FromBody] ComplianceRuleDetailRequestDto dto)
        {
            var result = await _complianceRuleService.UpdateComplianceRuleAsync(id, dto);
            return Ok(result);
        }
        [HttpGet("get-all")]
        public async Task<IActionResult> GetAllAsync()
        {
            var result = await _complianceRuleService.GetAllComplianceRulesAsync();
            return Ok(result);
        }

        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var result = await _complianceRuleService.GetComplianceRuleByIdAsync(id);
            if (result == null)
                return NotFound($"No compliance rule found with ID: {id}");

            return Ok(result);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteComplianceRuleDetail(int id)
        {
            var success = await _complianceRuleService.DeleteComplianceRuleDetailAsync(id);

            if (!success)
                return NotFound(new { message = $"Compliance rule with ID {id} does not exist." });

            return Ok(new { message = $"Compliance rule with ID {id} has been soft deleted successfully." });
        }
    }
}
