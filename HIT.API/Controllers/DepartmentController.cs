using HIT.BLL.Interfaces;
using HIT.BLL.Services;
using HIT.Common.DTOs.Department;
using HIT.Common.Helpers;
using Microsoft.AspNetCore.Mvc;
using HIT.DAL.Models;


namespace HIT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _service;

        public DepartmentController(IDepartmentService service)
        {
            _service = service;
        }

        // ➕ Create one
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DepartmentRequest request)
        {
            var id = await _service.CreateAsync(request);
            return Ok(new { id });
        }

        // 🧩 Bulk create
        [HttpPost("bulk")]
        public async Task<IActionResult> BulkInsert([FromBody] DepartmentBulkRequest request)
        {
            if (request.Departments == null || !request.Departments.Any())
                return BadRequest("No departments to insert.");

            var ids = await _service.CreateBulkAsync(request.Departments);
            return Ok(new { Success = true, InsertedIds = ids });
        }

        // 🔍 Get by ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var dept = await _service.GetByIdAsync(id);
            return dept == null ? NotFound() : Ok(dept);
        }

        // 📃 Get all
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _service.GetAllAsync();
            return Ok(list);
        }

        // ✏️ Update department by ID
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] DepartmentRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Name))
                return BadRequest("Invalid request. Department name is required.");

            var result = await _service.UpdateAsync(id, request);

            if (result)
                return Ok("✅ Department updated successfully.");

            return NotFound($"❌ Department with ID {id} not found or update failed.");
        }

        // ❌ Delete
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _service.DeleteAsync(id);
                if (deleted)
                    return Ok($"✅ Department with ID {id} deleted successfully.");

                return NotFound($"❌ Department with ID {id} not found.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"💥 Internal error: {ex.Message}");
            }
        }
        [HttpGet("export")]
        public async Task<IActionResult> ExportDepartments()
        {
            var data = await _service.GetAllAsync();
            var bytes = await _service.ExportToExcelBytesAsync(data);

            return File(bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "Departments.xlsx");
        }

        [HttpPost("importdept")]
        public async Task<IActionResult> ImportFromExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Upload a valid Excel file.");

            try
            {
                using var stream = file.OpenReadStream();
                var imported = ExcelHelper.ImportFromExcel<DepartmentRequest>(stream);

                await _service.BulkInsertAsync(imported);

                return Ok($"{imported.Count} departments imported successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Import failed: {ex.Message}");
            }
        }
    }
}
