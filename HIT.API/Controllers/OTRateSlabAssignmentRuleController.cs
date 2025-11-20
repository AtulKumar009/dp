using HIT.BLL.Interfaces.Policy.Compliance;
using HIT.Common.DTOs.Policy.Compliance;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OTRateSlabAssignmentRuleController : ControllerBase
    {
        private readonly IOTRateSlabAssignmentRuleService _service;

        public OTRateSlabAssignmentRuleController(IOTRateSlabAssignmentRuleService service)
        {
            _service = service;
        }

        // GET: api/OTRateSlabAssignmentRule
        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        // GET: api/OTRateSlabAssignmentRule/{id}
        [HttpGet("{id}", Name = "GetOTRateSlabAssignmentRuleById")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        // POST: api/OTRateSlabAssignmentRule
        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] OTRateSlabAssignmentRuleRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var id = await _service.CreateAsync(dto);
            return CreatedAtRoute("GetOTRateSlabAssignmentRuleById", new { id }, id);
        }

        // PUT: api/OTRateSlabAssignmentRule/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] OTRateSlabAssignmentRuleRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var success = await _service.UpdateAsync(id, dto);
            if (!success) return NotFound();

            return NoContent();
        }

        // DELETE: api/OTRateSlabAssignmentRule/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var success = await _service.DeleteAsync(id);
            if (!success) return NotFound();

            return NoContent();
        }
    }
}
