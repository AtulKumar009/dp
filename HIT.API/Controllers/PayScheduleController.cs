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
        private readonly ILogger<PayScheduleController> _logger;


        public PayScheduleController(
            IPayScheduleService service, 
            IPayScheduleImportExportService importExportService
            
            ,
            ILogger<PayScheduleController> logger)
        {
            _service = service;
            _importExportService = importExportService; // ✅ correctly assign to the class field
            _logger = logger;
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
            {
                return BadRequest(new
                {
                    Code = 400,
                    Message = "File is empty or missing."
                });
            }

            try
            {
                _logger.LogInformation("📥 PaySchedule import started. File: {FileName}", file.FileName);

                int importedCount = await _service.ImportFromExcelAsync(file);

                _logger.LogInformation("✅ PaySchedule import completed. Total imported: {Count}", importedCount);

                return Ok(new
                {
                    Code = 200,
                    Message = "Pay Schedules imported successfully.",
                    Count = importedCount
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error during PaySchedule import.");

                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Code = 500,
                    Message = "Bruh… import failed. Something cooked itself.",
                    Error = ex.Message
                });
            }
        }

        [HttpGet("export")]
        public async Task<IActionResult> ExportToExcel()
        {
            try
            {
                var fileBytes = await _service.ExportToExcelAsync();
                var fileName = $"PaySchedules_{DateTime.UtcNow:yyyyMMdd_HHmmss}.xlsx";

                return File(fileBytes,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    fileName);
            }
            catch (Exception ex)
            {
                // Log it — because silent failures are worse than Monday mornings

                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Code = 500,
                    Message = "Bruh… export failed. Something snapped in the matrix.",
                    Error = ex.Message
                });
            }
        }

    }
}
