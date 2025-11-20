using HIT.BLL.Interfaces.SalaryCalculation;
using HIT.Common.DTOs.SalaryCalculation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace HIT.API.Controllers.SalaryCalculation
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeSalaryController : ControllerBase
    {
        private readonly IEmployeeSalaryService _employeeSalaryService;
        private readonly ILogger<EmployeeSalaryController> _logger;

        public EmployeeSalaryController(
            IEmployeeSalaryService employeeSalaryService,
            ILogger<EmployeeSalaryController> logger)
        {
            _employeeSalaryService = employeeSalaryService;
            _logger = logger;
        }

        // ✅ CREATE
        [HttpPost("create")]
        public async Task<IActionResult> CreateEmployeeSalary([FromBody] EmployeeSalaryRequest model)
        {
            try
            {
                if (model == null)
                    return BadRequest(new { success = false, message = "Invalid request payload." });

                var result = await _employeeSalaryService.CreateEmployeeSalaryAsync(model);
                if (result == null)
                    return StatusCode(500, new { success = false, message = "Failed to create employee salary record." });

                return StatusCode(201, new
                {
                    success = true,
                    message = "Employee salary created successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating employee salary.");
                return StatusCode(500, new { success = false, message = "An error occurred while creating salary.", error = ex.Message });
            }
        }

        // ✅ UPDATE
        [HttpPut("update")]
        public async Task<IActionResult> UpdateEmployeeSalary([FromBody] EmployeeSalaryUpdateRequest model)
        {
            if (model == null)
                return BadRequest(new { success = false, message = "Invalid request payload." });

            try
            {
                bool updated = await _employeeSalaryService.UpdateEmployeeSalaryAsync(model);
                if (!updated)
                    return NotFound(new { success = false, message = "Employee salary not found or update failed." });

                return Ok(new
                {
                    success = true,
                    message = "Employee salary updated successfully."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating employee salary.");
                return StatusCode(500, new { success = false, message = "An error occurred while updating salary.", error = ex.Message });
            }
        }

        // ✅ GET BY ID
        [HttpGet("{salaryId}")]
        public async Task<IActionResult> GetEmployeeSalaryById(int salaryId)
        {
            try
            {
                var result = await _employeeSalaryService.GetEmployeeSalaryByIdAsync(salaryId);
                if (result == null)
                    return NotFound(new { success = false, message = "Employee salary record not found." });

                return Ok(new
                {
                    success = true,
                    message = "Employee salary fetched successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching employee salary by ID.");
                return StatusCode(500, new { success = false, message = "An error occurred while fetching salary.", error = ex.Message });
            }
        }

        // ✅ GET ALL
        [HttpGet("all")]
        public async Task<IActionResult> GetAllEmployeeSalaries()
        {
            try
            {
                var result = await _employeeSalaryService.GetAllEmployeeSalariesAsync();

                if (result == null || !result.Any())
                    return NotFound(new { success = false, message = "No employee salary records found." });

                return Ok(new
                {
                    success = true,
                    message = "Employee salaries fetched successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all employee salaries.");
                return StatusCode(500, new { success = false, message = "An error occurred while fetching salaries.", error = ex.Message });
            }
        }

        // ✅ BULK INSERT / UPDATE
        [HttpPost("bulk-insert-update")]
        public async Task<IActionResult> BulkInsertOrUpdate([FromBody] IEnumerable<EmployeeSalaryRequest> salaries)
        {
            try
            {
                if (salaries == null || !salaries.Any())
                    return BadRequest(new { success = false, message = "Salary list cannot be empty." });

                var affected = await _employeeSalaryService.BulkInsertOrUpdateAsync(salaries);
                return Ok(new
                {
                    success = true,
                    message = $"{affected} records inserted/updated successfully."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error performing bulk insert/update on employee salaries.");
                return StatusCode(500, new { success = false, message = "An error occurred while processing bulk operation.", error = ex.Message });
            }
        }
        [HttpGet("export")]
        public async Task<IActionResult> ExportSalaries()
        {
            var fileBytes = await _employeeSalaryService.ExportEmployeeSalariesToExcelAsync();
            return File(fileBytes,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "EmployeeSalaries.xlsx");
        }

        [HttpPost("import")]
        public async Task<IActionResult> ImportSalaries(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { success = false, message = "No file uploaded." });

            try
            {
                // Import and get the list of processed items
                var processedCount = await _employeeSalaryService.ImportEmployeeSalariesFromExcelAsync(file);

                return Ok(new
                {
                    success = true,
                    message = $"{processedCount} salaries imported successfully."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error importing employee salaries.");
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        // ✅ PARTIAL UPDATE — Update salary by EmployeeId
        [HttpPatch("employee/update-salary")]
        public async Task<IActionResult> UpdateSalaryByEmployeeId([FromBody] EmployeeSalaryPartialUpdateRequest request)
        {
            if (request == null)
                return BadRequest(new { success = false, message = "Invalid request payload." });

            try
            {
                bool isUpdated = await _employeeSalaryService.UpdateSalaryByEmployeeIdAsync(request);

                if (!isUpdated)
                {
                    _logger.LogWarning("No salary record updated for EmployeeId={EmployeeId}", request.EmployeeId);
                    return NotFound(new { success = false, message = "Salary record not found or update failed." });
                }

                _logger.LogInformation("Employee salary updated successfully for EmployeeId={EmployeeId}", request.EmployeeId);
                return Ok(new
                {
                    success = true,
                    message = "Employee salary updated successfully."
                });
            }
            catch (ArgumentNullException ex)
            {
                _logger.LogError(ex, "Invalid update request received for EmployeeId={EmployeeId}", request?.EmployeeId);
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating salary for EmployeeId={EmployeeId}", request?.EmployeeId);
                return StatusCode(500, new { success = false, message = "An error occurred while updating employee salary.", error = ex.Message });
            }
        }
        // ✅ GET SALARY BY EMPLOYEE ID
        [HttpGet("employee/{employeeId}")]
        public async Task<IActionResult> GetSalaryByEmployeeId(int employeeId)
        {
            try
            {
                var result = await _employeeSalaryService.GetSalaryByEmployeeId(employeeId);
                if (result == null)
                    return NotFound(new { success = false, message = "Salary record not found for the employee." });

                return Ok(new
                {
                    success = true,
                    message = "Salary fetched successfully for the employee.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching salary for EmployeeId={EmployeeId}", employeeId);
                return StatusCode(500, new { success = false, message = "An error occurred while fetching salary.", error = ex.Message });
            }
        }
    }
}
