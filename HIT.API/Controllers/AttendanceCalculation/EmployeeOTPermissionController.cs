using HIT.BLL.Interfaces.Attendance;
using HIT.Common.DTOs.Attendance;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.API.Controllers.AttendanceCalculation
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeOTPermissionController : ControllerBase
    {
        private readonly IEmployeeOTPermissionService _otService;
        private readonly ILogger<EmployeeOTPermissionController> _logger;

        public EmployeeOTPermissionController(
            IEmployeeOTPermissionService otService,
            ILogger<EmployeeOTPermissionController> logger)
        {
            _otService = otService;
            _logger = logger;
        }

        // ===== Create or Update =====
        [HttpPost("createOTPermission")]
        public async Task<IActionResult> CreateOrUpdate([FromBody] EmployeeOTPermissionRequest request)
        {
            if (request == null) return BadRequest(new { StatusCode = 400, Message = "Request payload cannot be null", Data = (object)null });

            try
            {
                var result = await _otService.CreateOrUpdateAsync(request);
                return Ok(new { StatusCode = 200, Message = "OT permission saved successfully", Data = result });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { StatusCode = 401, Message = ex.Message, Data = (object)null });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { StatusCode = 500, Message = "Failed to save OT permission", Error = ex.Message, Data = (object)null });
            }
        }

        // ===== Update only =====
        [HttpPut("updateOTPermission")]
        public async Task<IActionResult> Update([FromBody] EmployeeOTPermissionUpdateRequest request)
        {
            if (request == null) return BadRequest(new { StatusCode = 400, Message = "Request payload cannot be null", Data = (object)null });

            try
            {
                var result = await _otService.UpdateAsync(request);
                return Ok(new { StatusCode = 200, Message = "OT permission updated successfully", Data = result });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { StatusCode = 401, Message = ex.Message, Data = (object)null });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { StatusCode = 500, Message = "Failed to update OT permission", Error = ex.Message, Data = (object)null });
            }
        }

        // ===== Get by EmployeeId =====
        [HttpGet("{employeeId}")]
        public async Task<IActionResult> GetByEmployeeId(int employeeId)
        {
            try
            {
                var result = await _otService.GetByEmployeeIdAsync(employeeId);

                if (result == null)
                {
                    // No OT permission found → 404
                    return NotFound(new
                    {
                        StatusCode = 404,
                        Message = "No OT permission found for this employee."
                    });
                }

                // OT permission exists → 200
                return Ok(new
                {
                    StatusCode = 200,
                    Message = "OT permission fetched successfully",
                    Data = result
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    StatusCode = 401,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Message = "Failed to fetch OT permission",
                    Error = ex.Message
                });
            }
        }
        [HttpGet("all")]
        public async Task<IActionResult> GetAllByCompanyId()
        {
            try
            {
                var result = await _otService.GetAllByCompanyIdAsync();
                return Ok(new
                {
                    StatusCode = 200,
                    Message = "OT permissions fetched successfully",
                    Data = result
                });
            }
            catch (InvalidOperationException ex)
            {
                // No data found - return 404 instead of 200
                return NotFound(new
                {
                    StatusCode = 404,
                    Message = ex.Message
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    StatusCode = 401,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Message = "Failed to fetch OT permissions",
                    Error = ex.Message
                });
            }
        }


    }
}
