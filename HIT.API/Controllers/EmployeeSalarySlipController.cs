using HIT.DAL.Interfaces.EmployeeSalarySlip;
using Microsoft.AspNetCore.Mvc;


namespace HIT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeSalarySlipController : ControllerBase
    {
        private readonly IEmployeeSalarySlipRepository _employeeSalarySlipRepository;
        public EmployeeSalarySlipController(IEmployeeSalarySlipRepository employeeSalarySlipRepository)
        {
            _employeeSalarySlipRepository = employeeSalarySlipRepository;
        }
        [HttpGet("get")]
        public async Task<IActionResult> GetEmployeeSalarySlips(int employeeId, int year, int month)
        {
            var monthYear = new DateTime(year, month, 1);
            var salarySlips = await _employeeSalarySlipRepository.GetEmployeeSalarySlipsAsync(employeeId, monthYear);
            return Ok(salarySlips);
        }

    }
}