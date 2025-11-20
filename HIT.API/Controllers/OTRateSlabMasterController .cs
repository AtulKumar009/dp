using HIT.BLL.Interfaces.Policy.Compliance;
using HIT.Common.DTOs.Policy.Compliance;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OTRateSlabMasterController : ControllerBase
    {
        private readonly IOTRateSlabMasterService _otRateSlabService;

        public OTRateSlabMasterController(IOTRateSlabMasterService otRateSlabService)
        {
            _otRateSlabService = otRateSlabService;
        }
        [HttpPost("create")]
        public async Task<IActionResult> CreateOTRateSlab([FromBody] OTRateSlabMasterRequest dto)
        {
            if (dto == null)
                return BadRequest("Request body is null.");

            try
            {
                var createdResponse = await _otRateSlabService.CreateOTRateSlabAsync(dto);
                return Ok(createdResponse);
            }
            catch (Exception ex)
            {
                // Log exception (not shown here)
                return StatusCode(500, $"Error creating OT Rate Slab: {ex.Message}");
            }
        }
        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateOTRateSlab(int id, [FromBody] OTRateSlabMasterRequest dto)
        {
            if (dto == null)
                return BadRequest("Invalid request body.");

            try
            {
                var updatedSlab = await _otRateSlabService.UpdateOTRateSlabAsync(id, dto);

                if (updatedSlab != null)
                {
                    return Ok(new
                    {
                        Message = "OT Rate Slab updated successfully.",
                        Data = updatedSlab
                    });
                }
                else
                {
                    return NotFound("OT Rate Slab not found.");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error updating OT Rate Slab: {ex.Message}");
            }
        }
        [HttpGet("all")]
        public async Task<IActionResult> GetAllOTRateSlabs()
        {
            var slabs = await _otRateSlabService.GetAllOTRateSlabsAsync();
            return Ok(slabs);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOTRateSlabById(int id)
        {
            var slab = await _otRateSlabService.GetOTRateSlabByIdAsync(id);
            if (slab == null)
                return NotFound($"OT Rate Slab with ID {id} not found.");

            return Ok(slab);
        }
    }
}
