
using HIT.BLL.Interfaces;
using HIT.Common.DTOs.Designation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace HIT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DesignationController : ControllerBase
    {
        private readonly IDesignationService _designationService;

        public DesignationController(IDesignationService designationService)
        {
            _designationService = designationService;
        }

        // 🔹 GET: api/designation
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _designationService.GetAllAsync();
            return Ok(result);
        }

        // 🔹 GET: api/designation/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var designation = await _designationService.GetByIdAsync(id);
            if (designation == null) return NotFound("Designation not found.");
            return Ok(designation);
        }

        // 🔹 POST: api/designation
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DesignationRequest request)
        {
            var id = await _designationService.CreateAsync(request);
            return Ok(new { message = "Designation created successfully", id });
        }

        // 🔹 PUT: api/designation/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] DesignationRequest request)
        {
            var success = await _designationService.UpdateAsync(id, request);
            if (!success) return NotFound("Designation not found.");
            return Ok(new { message = "Designation updated successfully" });
        }

        // 🔹 DELETE: api/designation/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _designationService.DeleteAsync(id);
            if (!success) return NotFound("Designation not found.");
            return Ok(new { message = "Designation deleted successfully" });
        }

        // 🔹 POST: api/designation/bulk
        [HttpPost("bulk")]
        public async Task<IActionResult> BulkInsert([FromBody] List<DesignationRequest> requests)
        {
            var ids = await _designationService.BulkInsertAsync(requests);
            return Ok(new { message = "Bulk insert completed", insertedIds = ids });
        }

        // 🔹 POST: api/designation/import
        [HttpPost("import")]
        public async Task<IActionResult> ImportWithSummary([FromBody] List<DesignationRequest> requests)
        {
            var result = await _designationService.ImportWithSummaryAsync(requests);
            return Ok(new
            {
                message = "Import completed",
                inserted = result.InsertedIds.Length,
                skipped = result.SkippedDuplicates
            });
        }
        [HttpGet("export")]
        public async Task<IActionResult> ExportDesignations()
        {
            var data = await _designationService.GetAllAsync();

            var stream = await _designationService.ExportToExcelAsync(data);

            return File(stream,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "Designations.xlsx");
        }

    }
}
