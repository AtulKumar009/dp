using HIT.BLL.Interfaces.AdvancePay;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers.AdvancePay
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SalaryDeductionController : ControllerBase
    {
        private readonly ISalaryDeductionService _deductionService;

        public SalaryDeductionController(ISalaryDeductionService deductionService)
        {
            _deductionService = deductionService;
        }

        /// <summary>
        /// Process monthly salary deductions for all employees
        /// (Usually called by payroll processing system)
        /// </summary>
        [HttpPost("process-monthly")]
        [Authorize(Roles = "Admin,HR,Payroll")]
        public async Task<IActionResult> ProcessMonthlyDeductions([FromQuery] int companyId, [FromQuery] int month, [FromQuery] int year)
        {
            try
            {
                var results = await _deductionService.ProcessMonthlyDeductionsAsync(companyId, month, year);
                return Ok(new
                {
                    success = true,
                    message = $"Processed {results.Count} employees",
                    totalDeducted = results.Sum(r => r.TotalDeducted),
                    results
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Deduction processing failed", details = ex.Message });
            }
        }

        /// <summary>
        /// Get pending deductions for an employee
        /// </summary>
        [HttpGet("pending/{employeeId}")]
        public async Task<IActionResult> GetPendingDeductions(int employeeId, [FromQuery] int companyId)
        {
            try
            {
                var pending = await _deductionService.GetPendingDeductionsByEmployeeAsync(employeeId, companyId);
                return Ok(pending);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Failed to retrieve pending deductions", details = ex.Message });
            }
        }

        /// <summary>
        /// Process deductions for a single employee (for ad-hoc processing)
        /// </summary>
        [HttpPost("process-employee")]
        [Authorize(Roles = "Admin,HR,Payroll")]
        public async Task<IActionResult> ProcessEmployeeDeduction([FromQuery] int employeeId, [FromQuery] int companyId, [FromQuery] DateTime payrollDate)
        {
            try
            {
                var result = await _deductionService.ProcessSingleEmployeeDeductionAsync(employeeId, companyId, payrollDate);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Deduction processing failed", details = ex.Message });
            }
        }
    }

}
