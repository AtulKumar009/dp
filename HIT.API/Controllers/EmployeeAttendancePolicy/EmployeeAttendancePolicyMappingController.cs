using HIT.BLL.Interfaces.Policy.AttendancePolicy;
using HIT.Common.DTOs.Policy.AttendancePolicy;
using Microsoft.AspNetCore.Mvc;
using System;
using System.ComponentModel.DataAnnotations;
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


        [HttpGet("export")]
        public async Task<IActionResult> ExportEmployeePolicies()
        {
            try
            {
                var fileBytes = await _service.ExportEmployeePoliciesAsync();

                if (fileBytes == null || fileBytes.Length == 0)
                    return ApiResponse(null, "No employee policies found to export", 404);

                var fileName = $"EmployeePolicies_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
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
        public class EmployeePolicyImportRequest
        {
            [Required]
            public IFormFile File { get; set; }
        }

        [HttpPost("import-attendance-policy")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> ImportEmployeePolicies([FromForm] EmployeePolicyImportRequest request)
        {
            if (request.File == null || request.File.Length == 0)
                return BadRequest(new { success = false, message = "No file uploaded." });

            try
            {
                using var ms = new MemoryStream();
                await request.File.CopyToAsync(ms);
                ms.Position = 0;

                var summary = await _service.ImportEmployeePolicyAsync(ms);
                return Ok(new { success = true, message = "Employee policies imported successfully", data = summary });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Internal server error: {ex.Message}" });
            }
        }
    }
}
