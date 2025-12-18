using HIT.BLL.Interfaces.Salary;
using HIT.Common.DTOs.Salary;
using HIT.Common.DTOs.SalaryCalculation;
using HIT.Common.Helpers;
using HIT.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;

namespace HIT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalaryController : ControllerBase
    {
        private readonly ISalaryService _salaryService;

        public SalaryController(ISalaryService salaryService)
        {
            _salaryService = salaryService;
        }

        // 🔨 CREATE Salary
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] SalaryDetailsRequestDto request)
        {
            try
            {
                var result = await _salaryService.CreateSalaryAsync(request);

                return Ok(new
                {
                    message = "Salary created successfully",
                    data = result,
                    ignoredComponents = result.IgnoredComponents ?? new List<string>()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error creating salary", error = ex.Message });
            }
        }

        // ✏️ UPDATE Salary
        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] SalaryDetailsRequestDto request)
        {
            try
            {
                var result = await _salaryService.UpdateSalaryAsync(request);

                return Ok(new
                {
                    message = "Salary updated successfully",
                    data = result,
                    ignoredComponents = result.IgnoredComponents ?? new List<string>()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error updating salary", error = ex.Message });
            }
        }

        // 🔎 GET by SalaryId
        [HttpGet("{salaryId}")]
        public async Task<IActionResult> GetById(int salaryId)
        {
            try
            {
                var result = await _salaryService.GetSalaryByIdAsync(salaryId);
                if (result == null)
                    return NotFound(new { message = "Salary record not found" });

                return Ok(new { data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving salary", error = ex.Message });
            }
        }

        // 📅 GET by Employee + Month + Year
        [HttpGet("by-employee")]
        public async Task<IActionResult> GetByEmployee([FromQuery] int employeeId, [FromQuery] int year, [FromQuery] int month)
        {
            try
            {
                var result = await _salaryService.GetSalaryByEmployeeAsync(employeeId, year, month);
                return Ok(new { data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving employee salary", error = ex.Message });
            }
        }

        // 📆 GET Salary Periods
        [HttpGet("periods")]
        public async Task<IActionResult> GetSalaryPeriods([FromQuery] int employeeId)
        {
            try
            {
                var result = await _salaryService.GetSalaryPeriodsAsync(employeeId);
                return Ok(new { data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving salary periods", error = ex.Message });
            }
        }
        [HttpGet("ExportSalary")]
        public async Task<IActionResult> ExportSalary(int employeeId, int year, int month)
        {
            var fileBytes = await _salaryService.ExportSalaryAsync(employeeId, year, month);
            return File(fileBytes,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "SalaryDetails.xlsx");
        }
        
        [HttpGet("ExportAllSalaries")]
        public async Task<IActionResult> ExportAllSalaries()
        {
            try
            {
                var fileBytes = await _salaryService.ExportAllSalariesAsync();
                var fileName = "AllSalaries.xlsx";

                // Return the file directly with proper content type
                return File(fileBytes,
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            fileName);
            }
            catch (Exception ex)
            {
                // Return JSON with status/message if error occurs
                var errorResponse = new
                {
                    Status = false,
                    Message = $"Error exporting all salaries: {ex.Message}"
                };
                return BadRequest(errorResponse);
            }
        }
        [HttpPost("ImportSalary")]
        public async Task<IActionResult> ImportSalaries(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            try
            {
                using var stream = new MemoryStream();
                await file.CopyToAsync(stream);
                stream.Position = 0;

                // Import Excel into SalaryEntity
                var salaries = ExcelHelper.ImportFromExcel<SalaryEntity>(
                    stream,
                    ignoreProperties: new[] { "EmployeeId" } // prevent overwriting ID
                );

                await _salaryService.BulkInsertOrUpdateSalariesByCodeAsync(salaries);

                return Ok(new { Message = $"{salaries.Count} salaries processed successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error importing salaries: {ex.Message}");
            }
        }
        // 🆕 GET all salaries by Month
        [HttpGet("month/{month}")]
        public async Task<IActionResult> GetAllByMonth(int month)
        {
            try
            {
                var result = await _salaryService.GetAllSalariesByMonthAsync(month);
                return Ok(new { data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving salaries by month", error = ex.Message });
            }
        }

        // 🆕 GET all salaries by Year
        [HttpGet("year/{year}")]
        public async Task<IActionResult> GetAllByYear(int year)
        {
            try
            {
                var result = await _salaryService.GetAllSalariesByYearAsync(year);
                return Ok(new { data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving salaries by year", error = ex.Message });
            }
        }
        [HttpGet("employee-salaries")]
        public async Task<IActionResult> GetSalariesByEmployeeId([FromQuery] int employeeId, [FromQuery] int month, [FromQuery] int year)
        {
            try
            {
                var result = await _salaryService.GetSalariesByEmployeeIdAsync(employeeId, month, year);
                return Ok(new { data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving employee salaries", error = ex.Message });
            }
        }
       
    }
}
