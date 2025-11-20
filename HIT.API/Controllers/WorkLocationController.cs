using HIT.BLL.Interfaces;
using HIT.Common.DTOs.WorkLocation;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkLocationController : ControllerBase
    {
        private readonly IWorkLocationService _service;

        public WorkLocationController(IWorkLocationService service)
        {
            _service = service;
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] WorkLocationRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.CreateAsync(request);
            if (result == null)
                return Conflict("Duplicate work location exists.");

            return Ok(result);
        }

        // READ - Get by ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            int companyId = _service.GetCurrentCompanyId();
            var result = await _service.GetByIdAsync(id, companyId);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        // READ - Get all
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            int companyId = _service.GetCurrentCompanyId();
            var list = await _service.GetAllAsync(companyId);
            return Ok(list);
        }

        [HttpPut("WorkLocation/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] WorkLocationRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var success = await _service.UpdateAsync(id, request);
            if (!success)
                return NotFound("Work location not found or failed to update.");

            // fetch the updated record
            int companyId = _service.GetCurrentCompanyId();
            var updated = await _service.GetByIdAsync(id, companyId);
            return Ok(updated); // now returns 200 with JSON body
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            int companyId = _service.GetCurrentCompanyId();
            var toDelete = await _service.GetByIdAsync(id, companyId);
            if (toDelete == null)
                return NotFound("Work location not found.");

            var success = await _service.DeleteAsync(id);
            if (!success)
                return StatusCode(500, "Failed to delete WorkLocation.");

            return Ok(toDelete); // return deleted entity details
        }

        // IMPORT Excel
        [HttpPost("import")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> ImportFromExcel([FromForm] WorkLocationImportRequest request)
        {
            if (request.File == null || request.File.Length == 0)
                return BadRequest("No file uploaded.");

            int companyId = _service.GetCurrentCompanyId();
            using var stream = request.File.OpenReadStream();
            var result = await _service.ImportFromExcelAsync(stream, companyId);

            return Ok(result);
        }

        // EXPORT Excel
        [HttpGet("export")]
        public async Task<IActionResult> ExportToExcel()
        {
            int companyId = _service.GetCurrentCompanyId();
            var file = await _service.ExportToExcelAsync(companyId);

            return File(file,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "WorkLocations.xlsx");
        }
    }
}
