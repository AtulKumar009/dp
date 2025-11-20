using HIT.BLL.Interfaces.Policy.AttendancePolicy;
using HIT.Common.DTOs.Policy.AttendancePolicy;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace HIT.API.Controllers.EmployeeAttendancePolicy
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeAttendancePolicyMappingController : ControllerBase
    {
        private readonly IEmployeeAttendancePolicyService _service;

        public EmployeeAttendancePolicyMappingController(IEmployeeAttendancePolicyService service)
        {
            _service = service;
        }

        // Standardized API response
        private IActionResult ApiResponse(object data = null, string message = "Success", int statusCode = 200)
        {
            return StatusCode(statusCode, new
            {
                StatusCode = statusCode,
                Message = message,
                Response = data
            });
        }

        [HttpPost("assign-policy")]
        public async Task<IActionResult> AssignPolicy([FromBody] AssignPolicyRequestDto dto)
        {
            try
            {
                var id = await _service.AssignPolicyToEmployeeAsync(dto);
                return ApiResponse(new { AssignedMappingId = id }, "Policy assigned successfully");
            }
            catch (ArgumentException ex)
            {
                return ApiResponse(null, ex.Message, 400);
            }
            catch (Exception ex)
            {
                return ApiResponse(null, ex.Message, 500);
            }
        }

        [HttpGet("active-policy/{employeeId}")]
        public async Task<IActionResult> GetActivePolicy(int employeeId, [FromQuery] DateTime? onDate = null)
        {
            try
            {
                var dto = new EmployeeActivePolicyRequestDto
                {
                    EmployeeId = employeeId,
                    OnDate = onDate
                };

                var policyId = await _service.GetActivePolicyIdForEmployeeAsync(dto);
                return ApiResponse(new { ActivePolicyId = policyId });
            }
            catch (ArgumentException ex)
            {
                return ApiResponse(null, ex.Message, 400);
            }
            catch (Exception ex)
            {
                return ApiResponse(null, ex.Message, 500);
            }
        }

        [HttpPost("remove-policy")]
        public async Task<IActionResult> RemovePolicy([FromBody] RemovePolicyRequestDto dto)
        {
            try
            {
                var success = await _service.RemovePolicyFromEmployeeAsync(dto);
                return ApiResponse(new { Removed = success }, success ? "Policy removed successfully" : "No policy removed");
            }
            catch (ArgumentException ex)
            {
                return ApiResponse(null, ex.Message, 400);
            }
            catch (Exception ex)
            {
                return ApiResponse(null, ex.Message, 500);
            }
        }

        [HttpGet("policies/{employeeId}")]
        public async Task<IActionResult> GetPoliciesByEmployee(int employeeId)
        {
            try
            {
                var response = await _service.GetPoliciesByEmployeeAsync(employeeId);
                return ApiResponse(response);
            }
            catch (ArgumentException ex)
            {
                return ApiResponse(null, ex.Message, 400);
            }
            catch (Exception ex)
            {
                return ApiResponse(null, ex.Message, 500);
            }
        }
    }
}
