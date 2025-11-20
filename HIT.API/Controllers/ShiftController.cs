using HIT.BLL.Interfaces;
using HIT.Common.DTOs.Shift;
using HIT.Common.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace HIT.API.Controllers
{
    [ApiController]
    [Route("api/shift")]
    public class ShiftController:ControllerBase
    {
        private readonly IShiftService _service;

        public ShiftController(IShiftService service)
        {
            _service = service;
        }

        //create shift
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ShiftRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var id = await _service.CreateShiftAsync(request);
            return Ok(new { id });
        }
        // 🔄 Update shift
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ShiftRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var updated = await _service.UpdateShiftAsync(id, request);
            return updated ? Ok("Updated successfully.") : NotFound();
        }

        // ❌ Delete
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteShiftAsync(id);
            return success ? Ok("Deleted.") : NotFound();
        }

        // 🔍 Get by ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var shift = await _service.GetShiftByIdAsync(id);
            return shift == null ? NotFound() : Ok(shift);
        }

        // 📃 Get all
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _service.GetAllShiftAsync();
            return Ok(list);
        }

        // 📤 Export to Excel
        [HttpGet("export")]
        public async Task<IActionResult> ExportToExcel()
        {
            var fileBytes = await _service.ExportShiftAsync();

            return File(
                fileBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Shifts_{DateTime.UtcNow:yyyyMMddHHmmss}.xlsx"
            );
        }

        // 📥 Import from Excel
        [HttpPost("importshift")]
        public async Task<IActionResult> ImportFromExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Please upload a valid Excel file.");

            try
            {
                using var stream = file.OpenReadStream();
                var importData = ExcelHelper.ImportFromExcel<ShiftRequest>(stream);

                if (importData == null || importData.Count == 0)
                    return BadRequest("No valid shift records found in Excel.");

                var ids = await _service.ImportShiftAsync(importData);

                return Ok(new { Inserted = ids.Length, Ids = ids });
            }
            catch (Exception ex)
            {
                return BadRequest($"Import failed: {ex.Message}");
            }
        }
    }
}
