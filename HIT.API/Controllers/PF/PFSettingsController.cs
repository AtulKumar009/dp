using HIT.BLL.Interfaces.PF;
using HIT.Common.DTOs.PF;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers.PF
{
    [ApiController]
    [Route("api/[controller]")]
    public class PFSettingsController : ControllerBase
    {
        private readonly IPFSettingsService _pfSettingsService;

        public PFSettingsController(IPFSettingsService pfSettingsService)
        {
            _pfSettingsService = pfSettingsService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPFSettings(int id)
        {
            try
            {
                var result = await _pfSettingsService.GetPFSettingsByIdAsync(id);
                if (result == null)
                    return NotFound(new { status = 404, message = $"PFSettings with ID {id} not found.", data = (object?)null });

                return Ok(new { status = 200, message = "PFSettings retrieved successfully.", data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = 500, message = "Something went wrong.", data = (object?)null });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPFSettings()
        {
            try
            {
                var results = await _pfSettingsService.GetAllPFSettingsAsync();
                return Ok(new { status = 200, message = "PFSettings list retrieved successfully.", data = results });
            }
            catch (Exception)
            {
                return StatusCode(500, new { status = 500, message = "Failed to fetch PFSettings.", data = (object?)null });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreatePFSettings([FromBody] createPFSettingsRequest request)
        {
            if (request == null)
                return BadRequest(new { status = 400, message = "Request body cannot be empty.", data = (object?)null });

            try
            {
                var created = await _pfSettingsService.CreatePFSettingsAsync(request);
                return CreatedAtAction(nameof(GetPFSettings), new { id = created.PFSettingsId },
                    new { status = 201, message = "PFSettings created successfully.", data = created });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { status = 400, message = ex.Message, data = (object?)null });
            }
            catch (Exception)
            {
                return StatusCode(500, new { status = 500, message = "Failed to create PFSettings.", data = (object?)null });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePFSettings(int id, [FromBody] UpdatePFSettingsRequest request)
        {
            if (request == null)
                return BadRequest(new { status = 400, message = "Request body cannot be empty.", data = (object?)null });

            try
            {
                var updated = await _pfSettingsService.UpdatePFSettingsAsync(id, request);
                if (updated == null)
                    return NotFound(new { status = 404, message = $"PFSettings with ID {id} not found.", data = (object?)null });

                return Ok(new { status = 200, message = "PFSettings updated successfully.", data = updated });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 500,
                    message = $"Failed to update PFSettings. {ex.Message}",
                    stackTrace = ex.StackTrace,
                    data = (object?)null
                });
            }
        }
    }
}
