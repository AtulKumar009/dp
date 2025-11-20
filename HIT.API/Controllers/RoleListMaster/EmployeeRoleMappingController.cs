using HIT.BLL.Interfaces.RoleListMaster;
using HIT.Common.DTOs.RoleListMaster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.API.Controllers.RoleListMaster
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeRoleMappingController : ControllerBase
    {
        private readonly IEmployeeRoleMappingService _employeeRoleMappingService;

        public EmployeeRoleMappingController(IEmployeeRoleMappingService employeeRoleMappingService)
        {
            _employeeRoleMappingService = employeeRoleMappingService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployeeRoleMapping([FromBody] EmployeeRoleMappingRequest model)
        {
            if (model == null)
                return BadRequest(new { message = "Role and Employee data is required." });

            try
            {
                // Optionally capture user info from token
                string createdBy = User.Identity?.IsAuthenticated == true
                    ? User.FindFirstValue(ClaimTypes.NameIdentifier)
                      ?? User.Identity?.Name
                      ?? User.FindFirstValue(ClaimTypes.Email)
                      ?? "System"
                    : "TestUser";

                var response = await _employeeRoleMappingService.CreateEmployeeRoleMappingAsync(model);

                return Ok(new
                {
                    message = "Employee Role mapped successfully",
                    data = response
                });
            }
            catch (SqlException ex)
            {
                string userMessage = ex.Message switch
                {
                    var msg when msg.Contains("UQ_EmployeeRoleMapping") =>
                        "This employee is already assigned to this role for the selected company.",
                    var msg when msg.Contains("FOREIGN KEY") =>
                        "The selected company or role does not exist. Please check your data.",
                    _ => "An error occurred while saving data. Please try again."
                };

                return StatusCode(500, new { message = userMessage });
            }
            catch
            {
                // Fallback for other exceptions
                return StatusCode(500, new { message = "Something went wrong. Please try again later." });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEmployeeRoleMapping()
        {
            try
            {
                var employeerolemapping = await _employeeRoleMappingService.GetAllEmployeeRoleMappingsByEmployeeAsync();
                return Ok(employeerolemapping);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    
                    message = "Error retrieving Employee role Mapping ",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }
        [HttpGet("approvers/all")]
        public async Task<IActionResult> GetAllApprovers()
        {
            var result = await _employeeRoleMappingService.GetAllApproversAsync();
            if (!result.Any())
                return NotFound(new { message = "No approvers found" });

            return Ok(result);
        }
    }
}
