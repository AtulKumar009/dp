using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms;
using HIT.DAL.Models.Forms;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers.Forms
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class LetterTypeController : ControllerBase
    {
        private readonly ILetterTypeService _service;

        public LetterTypeController(ILetterTypeService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _service.GetAllAsync();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _service.GetByIdAsync(id);
            if (data == null) return NotFound();
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] LetterTypeRequest dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var entity = new LetterTypeMaster
            {
                LetterTypeId = dto.LetterTypeId,
                LetterType = dto.LetterType,
                Description = dto.Description
            };

            var data = await _service.AddAsync(entity);
            return Ok(data);
        }

        // -------------------- UPDATED PUT USING DTO --------------------
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] LetterTypeRequest dto)
        {
            if (id != dto.LetterTypeId)
                return BadRequest("ID mismatch");

            var entity = new LetterTypeMaster
            {
                LetterTypeId = dto.LetterTypeId,
                LetterType = dto.LetterType,
                Description = dto.Description
            };

            var updated = await _service.UpdateAsync(entity);
            if (updated == null) return NotFound();

            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted) return NotFound();
            return Ok(new { message = "Deleted successfully" });
        }
    }
}
