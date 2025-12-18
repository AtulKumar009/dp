
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using HIT.BLL.Interfaces.Policy;
using HIT.DAL.Models.Policy;

namespace HIT.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HolidayListMasterController : ControllerBase
    {
        private readonly IHolidayListService _holidayService;

        public HolidayListMasterController(IHolidayListService holidayService)
        {
            _holidayService = holidayService;
        }

        [HttpPost("create-or-update")]
        public async Task<IActionResult> CreateOrUpdate(HolidayListMaster holiday)
        {
            try
            {
                var result = await _holidayService.CreateOrUpdateHolidayAsync(holiday);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error occurred while creating or updating holiday.", error = ex.Message });
            }
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var holidays = await _holidayService.GetAllHolidaysAsync();
                return Ok(holidays);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error occurred while retrieving holidays.", error = ex.Message });
            }
        }

        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var holiday = await _holidayService.GetHolidayByIdAsync(id);
                if (holiday == null)
                    return NotFound(new { message = "Holiday not found." });

                return Ok(holiday);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error occurred while retrieving holiday.", error = ex.Message });
            }
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _holidayService.DeleteHolidayAsync(id);
                if (result)
                {
                    return Ok(new { success = true, message = "Holiday deleted successfully." });
                }
                else
                {
                    return NotFound(new { success = false, message = "Holiday not found or already deleted." });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error occurred while deleting holiday.", error = ex.Message });
            }
        }
        // ✅ Export all holidays to Excel
        [HttpGet("export")]
        public async Task<IActionResult> ExportHolidays()
        {
            try
            {
                var excelData = await _holidayService.ExportHolidaysToExcelAsync();
                return File(excelData,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "Holidays.xlsx");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error occurred while exporting holidays.",
                    error = ex.Message
                });
            }
        }

        // ✅ Import holidays from uploaded Excel file
        [HttpPost("import-holiday")]
        [Consumes("multipart/form-data")]

        public async Task<IActionResult> ImportHolidays(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { success = false, message = "No file uploaded." });

            try
            {
                using var stream = new MemoryStream();
                await file.CopyToAsync(stream);
                stream.Position = 0;

                var importedHolidays = await _holidayService.ImportHolidaysFromExcelAsync(stream);

                return Ok(new
                {
                    success = true,
                    message = $"Imported {importedHolidays.Count} holidays successfully.",
                    data = importedHolidays
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error occurred while importing holidays.",
                    error = ex.Message
                });
            }
        }
    }
}
