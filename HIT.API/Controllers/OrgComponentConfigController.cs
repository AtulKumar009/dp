using HIT.BLL.Interfaces.Salary;
using HIT.Common.DTOs.Salary;
using Microsoft.AspNetCore.Mvc;
using HIT.BLL.Interfaces.Salary;
using HIT.Common.DTOs.Salary;



namespace HIT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrgComponentConfigController : ControllerBase
    {
        private readonly IOrgComponentConfigService _configService;

        public OrgComponentConfigController(IOrgComponentConfigService configService)
        {
            _configService = configService;
        }

        // 🔍 GET Configs by Org
        [HttpGet("by-org")]
        public async Task<IActionResult> GetByOrgId([FromQuery] int orgId)
        {
            try
            {
                var result = await _configService.GetAllComponentsAsync(orgId);
                return Ok(new { data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error fetching configs", error = ex.Message });
            }
        }

        // 📤 SAVE or UPDATE
        [HttpPost("save")]
        public async Task<IActionResult> SaveConfigs([FromBody] List<OrgComponentConfigDto> configs)
        {
            try
            {
                if (configs == null || !configs.Any())
                    return BadRequest(new { message = "No configs provided." });

                var savedConfigs = await _configService.UpdateComponentConfigAsync(configs);

                if (savedConfigs == null || !savedConfigs.Any())
                    return BadRequest(new { message = "Failed to save configs" });

                return Ok(new
                {
                    message = "Component configs saved successfully",
                    data = savedConfigs
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error saving configs", error = ex.Message });
            }
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _configService.GetComponentByIdAsync(id);
                if (result == null)
                    return NotFound(new { message = "Component not found" });

                return Ok(new { data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error fetching component", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateById(int id, [FromBody] OrgComponentConfigDto dto)
        {
            try
            {
                var updated = await _configService.UpdateComponentByIdAsync(id, dto);
                if (updated == null)
                    return NotFound(new { message = "Component not found or update failed" });

                return Ok(new { message = "Component updated successfully", data = updated });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error updating component", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var success = await _configService.DeleteComponentByIdAsync(id);
                if (!success)
                    return NotFound(new { message = "Component not found or deletion failed" });

                return Ok(new { message = "Component deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error deleting component", error = ex.Message });
            }
        }
    }
}
