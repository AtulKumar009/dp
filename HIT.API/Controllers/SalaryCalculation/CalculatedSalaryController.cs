using HIT.BLL.Interfaces.SalaryCalculation;
using HIT.BLL.Services.SalaryCalculation;
using HIT.Common.DTOs.SalaryCalculation;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers.SalaryCalculation
{
    [Route("api/[controller]")]
    [ApiController]
    public class CalculatedSalaryController : ControllerBase
    {
        private readonly ICalculatedSalaryService _calculatedSalaryService;

        public CalculatedSalaryController(ICalculatedSalaryService calculatedSalaryService)
        {
            _calculatedSalaryService = calculatedSalaryService;
        }

        // ------------------ Generate Salary ------------------
        [HttpPost("Generate")]
        public async Task<IActionResult> GenerateSalary([FromBody] CalculatedSalaryRequest request)
        {
            if (request == null || request.EmployeeId <= 0)
                return BadRequest(new { message = "Invalid request data" });

            try
            {
                var salary = await _calculatedSalaryService.GenereateSalaryEmployee(request);
                return Ok(new
                {
                    message = "Salary generated successfully",
                    data = salary
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Error generating salary: {ex.Message}" });
            }
        }


        // ------------------ Get All Calculated Salaries ------------------
        [HttpGet]
        public async Task<IActionResult> GetAllCalculatedSalaries()
        {
            try
            {
                var salaries = await _calculatedSalaryService.GetAllCalculatedSalariesAsync();
                return Ok(new
                {
                    message = "Calculated salaries fetched successfully",
                    data = salaries
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Error fetching salaries: {ex.Message}" });
            }
        }
        [HttpPost("GenerateAll")]
        public async Task<IActionResult> GenerateSalaryForAll([FromQuery] int month, [FromQuery] int year)
        {
            if (month <= 0 || month > 12 || year <= 2000)
                return BadRequest(new { message = "Invalid month or year" });

            try
            {
                var salaries = await _calculatedSalaryService.GenerateOrUpdateSalaryForAllEmployees(month, year);
                return Ok(new
                {
                    message = $"Bulk salary generation/update completed for {salaries.Count} employees",
                    data = salaries
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Error generating bulk salaries: {ex.Message}" });
            }
        }

        // ------------------ Get Salary By ID ------------------
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetCalculatedSalaryById(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Invalid salary ID" });

            try
            {
                var salary = await _calculatedSalaryService.GetCalculatedSalaryByIdAsync(id);
                if (salary == null)
                    return NotFound(new { message = "Salary not found" });

                return Ok(new
                {
                    message = "Salary fetched successfully",
                    data = salary
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Error fetching salary: {ex.Message}" });
            }
        }

        // ------------------ Calculate Salary From Attendance ------------------
        [HttpPost("CalculateFromAttendance")]
        public async Task<IActionResult> CalculateFromAttendance(
            [FromQuery] int month,
            [FromQuery] int year
           )
        {
            if (month <= 0 || month > 12)
                return BadRequest(new { message = "Month must be between 1 and 12." });

            if (year <= 2000)
                return BadRequest(new { message = "Invalid year provided." });

          

            try
            {
                var result = await _calculatedSalaryService.CalculateSalaryFromAttendanceAsync(month, year);

                return Ok(new
                {
                    message = $"Salary calculated successfully from attendance for {result.Count} employees",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = $"Error calculating salary from attendance: {ex.Message}"
                });
            }
        }
    }
}
