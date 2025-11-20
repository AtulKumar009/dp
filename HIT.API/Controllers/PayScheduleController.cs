using HIT.BLL.Interfaces;
using HIT.BLL.Services;
using HIT.Common.DTOs.PaySchedule;
using HIT.DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PayScheduleController : ControllerBase
    {
        private readonly IPayScheduleService _service;
        private readonly IPayScheduleImportExportService _importExportService;

        public PayScheduleController(IPayScheduleService service, IPayScheduleImportExportService importExportService)
        {
            _service = service;
            _importExportService = importExportService; // ✅ correctly assign to the class field
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] PayScheduleRequest request)
        {
            var id = await _service.CreateAsync(request);
            return Ok(new { Message = "Pay Schedule created", Id = id });
        }
        [HttpPost("create-bulk")]
        public async Task<IActionResult> CreateBulk([FromBody] PayScheduleBulkRequest request)
        {
            var ids = await _service.CreateBulkAsync(request);
            return Ok(new { Message = "Bulk pay schedules created", Ids = ids });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] PayScheduleRequest request)
        {
            var success = await _service.UpdateAsync(request, id);
            if (!success) return NotFound(new { Message = "Pay Schedule not found or update failed" });
            return Ok(new { Message = "Pay Schedule updated" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteAsync(id);
            if (!success) return NotFound(new { Message = "Pay Schedule not found or delete failed" });
            return Ok(new { Message = "Pay Schedule deleted" });
        }
        [HttpPost("pay-importley")]
        public async Task<IActionResult> ImportFromExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File is empty.");

            Console.WriteLine("📥 Import started: " + file.FileName);

            List<PaySchedule> importedData;
            try
            {
                using var stream = file.OpenReadStream();

                // Debug: peek into the first few bytes of the file
                byte[] buffer = new byte[Math.Min(256, file.Length)];
                await stream.ReadAsync(buffer, 0, buffer.Length);
                Console.WriteLine($"File preview (first {buffer.Length} bytes): {BitConverter.ToString(buffer)}");

                // Reset stream position before passing to service
                stream.Position = 0;

                importedData = await _importExportService.ImportAsync(stream);

                // Debug: print each row imported
                for (int i = 0; i < importedData.Count; i++)
                {
                    var item = importedData[i];
                    Console.WriteLine($"Row {i + 1}:");
                    foreach (var prop in item.GetType().GetProperties())
                    {
                        Console.WriteLine($"  {prop.Name}: '{prop.GetValue(item)}'");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Import failed: " + ex);
                throw;
            }

            Console.WriteLine($"✅ Total rows imported: {importedData.Count}");

            return Ok(new { Message = "Pay Schedules imported", Count = importedData.Count });
        }

        [HttpGet("export")]
        public async Task<IActionResult> ExportToExcel()
        {
            var fileBytes = await _importExportService.ExportAsync();
            var fileName = $"PaySchedules_{DateTime.UtcNow:yyyyMMdd_HHmmss}.xlsx";

            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
    }
}
