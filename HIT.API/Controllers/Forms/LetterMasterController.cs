using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms;
using HIT.DAL.Models.Forms;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace HIT.API.Controllers.Forms
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class LetterMasterController : ControllerBase
    {
        private readonly ILetterMasterService _service;

        public LetterMasterController(ILetterMasterService service)
        {
            _service = service;
        }

        // -------------------- GET ALL LETTERS -----------------------
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        // -------------------- GET BY ID -----------------------------
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound("Letter not found for this company.");
            return Ok(item);
        }

        // -------------------- FILTER LIST ---------------------------
        [HttpGet("filter")]
        public async Task<IActionResult> Filter(
            [FromQuery] string? letterType,
            [FromQuery] int? month,
            [FromQuery] string? searchText)
        {
            var result = await _service.GetByFiltersAsync(letterType, month, searchText);
            return Ok(result);
        }

        // -------------------- ADD LETTER ----------------------------
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] LetterMasterRequest dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var entity = new LetterMaster
            {
                LetterId = dto.LetterId,
                LetterType = dto.LetterType,
                EmployeeId = dto.EmployeeId,
                CandidateName = dto.CandidateName,
                IssuedBy = dto.IssuedBy,
                IssueDate = dto.IssueDate,
                PdfUrl = dto.PdfUrl,
                Description = dto.Description,
                Reason = dto.Reason,
                CustomFieldsJson = dto.CustomFieldsJson
                // CompanyId is handled inside service
            };

            var created = await _service.AddLetterAsync(entity);
            return Ok(created);
        }

        // -------------------- UPDATE LETTER -------------------------
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] LetterMasterRequest dto)
        {
            if (id != dto.LetterId)
                return BadRequest("ID mismatch.");

            var entity = new LetterMaster
            {
                LetterId = dto.LetterId,
                LetterType = dto.LetterType,
                EmployeeId = dto.EmployeeId,
                CandidateName = dto.CandidateName,
                IssuedBy = dto.IssuedBy,
                IssueDate = dto.IssueDate,
                PdfUrl = dto.PdfUrl,
                Description = dto.Description,
                Reason = dto.Reason,
                CustomFieldsJson = dto.CustomFieldsJson
            };

            var updated = await _service.UpdateLetterAsync(entity);
            if (updated == null)
                return NotFound("Letter not found or not in this company.");

            return Ok(updated);
        }


        // -------------------- DELETE LETTER -------------------------
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteLetterAsync(id);
            if (!deleted)
                return NotFound("Letter not found or not in this company.");

            return Ok(new { message = "Letter deleted successfully." });
        }
    }
}
