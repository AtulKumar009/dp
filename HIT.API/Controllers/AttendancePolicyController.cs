using HIT.BLL.Interfaces.Policy.AttendancePolicy;
using HIT.Common.DTOs.Policy.AttendancePolicy;
using HIT.Common.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttendancePolicyController : ControllerBase
    {
        private readonly IAttendancePolicyService _attendancePolicyService;
        private readonly ILogger<AttendancePolicyController> _logger;

        public AttendancePolicyController(
            IAttendancePolicyService attendancePolicyService,
            ILogger<AttendancePolicyController> logger)
        {
            _attendancePolicyService = attendancePolicyService;
            _logger = logger;
        }

        // --------------------------------------------------------------
        // CREATE POLICY
        // --------------------------------------------------------------
        [HttpPost]
        public async Task<IActionResult> CreateAttendancePolicyAsync([FromBody] AttendancePolicyRequest dto)
        {
            if (dto == null)
                return BadRequest(new { Status = 400, Message = "Invalid request body." });

            try
            {
                _logger.LogInformation("Creating attendance policy...");

                var response = await _attendancePolicyService.CreateAttendencePolicyAsync(dto);

                return Ok(new
                {
                    Status = 200,
                    Message = "Attendance Policy created successfully.",
                    Data = response
                });
            }
            catch (UserFriendlyException ex)
            {
                _logger.LogWarning(ex, "User-friendly error occurred.");

                return StatusCode(ex.StatusCode, new
                {
                    Status = ex.StatusCode,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error creating attendance policy.");
                return StatusCode(500, new
                {
                    Status = 500,
                    Message = "Something went wrong while creating the attendance policy. Please try again."
                });
            }
        }



        // --------------------------------------------------------------
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllAttendancePoliciesAsync()
        {
            try
            {
                _logger.LogInformation("Fetching all attendance policies...");

                var policies = await _attendancePolicyService.GetAttendancePolicyResponsesAsync();

                if (policies == null || !policies.Any())
                    return NotFound(new { Status = 404, Message = "No attendance policies found." });

                return Ok(new
                {
                    Status = 200,
                    Message = "Attendance policies fetched successfully.",
                    Data = policies
                });
            }
            catch (UserFriendlyException ex)
            {
                _logger.LogWarning(ex, "User-friendly error occurred.");

                // Return exact message from the exception
                return BadRequest(new
                {
                    Status = ex.StatusCode,  // usually 400
                    Message = ex.Message     // exact user-friendly message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error fetching policies.");

                // Include inner exception message optionally for debugging
                return StatusCode(500, new
                {
                    Status = 500,
                    Message = "Unable to fetch attendance policies at this moment.",
                    Details = ex.InnerException?.Message ?? ex.Message
                });
            }
        }


        // --------------------------------------------------------------
        // GET by EMPLOYEE
        // --------------------------------------------------------------
        [HttpGet("GetAllByEmployee/{employeeId:int}")]
        public async Task<IActionResult> GetAllPoliciesByEmployeeAsync(int employeeId)
        {
            try
            {
                _logger.LogInformation("Fetching policies for employee {EmployeeId}", employeeId);

                var result = await _attendancePolicyService.GetAllPoliciesByEmployeeAsync(employeeId);

                if (result == null || !result.Any())
                    return NotFound(new { Status = 404, Message = "No policies mapped to this employee." });

                return Ok(new
                {
                    Status = 200,
                    Message = "Employee policies fetched successfully.",
                    Data = result
                });
            }
            catch (UserFriendlyException ex)
            {
                _logger.LogWarning(ex, "User-friendly error occurred.");
                return BadRequest(new
                {
                    Status = ex.StatusCode,   // Usually 400
                    Message = ex.Message      // Exact user-friendly error
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error fetching employee policies.");
                return StatusCode(500, new
                {
                    Status = 500,
                    Message = "Something went wrong while fetching employee policies.",
                    Details = ex.InnerException?.Message ?? ex.Message // optional for debugging
                });
            }
        }

        // --------------------------------------------------------------
        // GET EMPLOYEE POLICY LIST
        // --------------------------------------------------------------
        [HttpGet("GetEmployeePolicyList")]
        public async Task<IActionResult> GetEmployeePolicyListAsync()
        {
            try
            {
                _logger.LogInformation("Fetching employee policy list...");

                var result = await _attendancePolicyService.GetEmployeePolicyListAsync();

                if (result == null || !result.Any())
                    return NotFound(new { Status = 404, Message = "No employee-policy mappings found." });

                return Ok(new
                {
                    Status = 200,
                    Message = "Employee-Policy list fetched successfully.",
                    Data = result
                });
            }
            catch (UserFriendlyException ex)
            {
                _logger.LogWarning(ex, "User-friendly error occurred.");
                return BadRequest(new
                {
                    Status = ex.StatusCode, // Typically 400
                    Message = ex.Message    // Exact user-friendly error
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error fetching employee-policy mappings.");
                return StatusCode(500, new
                {
                    Status = 500,
                    Message = "Unable to fetch employee-policy mappings. Please try again.",
                    Details = ex.InnerException?.Message ?? ex.Message // Optional for debugging
                });
            }
        }
        // --------------------------------------------------------------
        // UPDATE POLICY
        // --------------------------------------------------------------
        [HttpPut("{attendancePolicyId:int}")]
        public async Task<IActionResult> UpdateAttendancePolicyAsync(
            int attendancePolicyId,
            [FromBody] AttendancePolicyUpdateRequest dto)
        {
            if (dto == null)
                return BadRequest(new { Status = 400, Message = "Invalid request body." });

            try
            {
                _logger.LogInformation("Updating AttendancePolicyId={PolicyId}", attendancePolicyId);

                var updated = await _attendancePolicyService.UpdateAttendancePolicyAsync(dto, attendancePolicyId);

                return Ok(new
                {
                    Status = 200,
                    Message = "Attendance Policy updated successfully.",
                    Data = updated
                });
            }
            catch (UserFriendlyException ex)
            {
                _logger.LogWarning(ex, "User-friendly error occurred.");
                return BadRequest(new
                {
                    Status = ex.StatusCode,  // Typically 400
                    Message = ex.Message     // Clear user-friendly error
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error updating attendance policy.");
                return StatusCode(500, new
                {
                    Status = 500,
                    Message = "Something went wrong while updating the attendance policy.",
                    Details = ex.InnerException?.Message ?? ex.Message // Optional debug info
                });
            }
        }

    }
}
