using HIT.BLL.Interfaces.EmployeeLeave;
using HIT.Common.DTOs.EmployeeLeave;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HIT.API.Controllers.EmployeeLeave
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeLeaveController : ControllerBase
    {
        private readonly IEmployeeLeaveService _employeeLeaveService;

        public EmployeeLeaveController(IEmployeeLeaveService employeeLeaveService)
        {
            _employeeLeaveService = employeeLeaveService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployeeApplyLeave([FromBody] EmployeeLeaveRequest request)
        {
            if (request == null)
            {
                Console.WriteLine("[DEBUG] CreateEmployeeApplyLeave: Request body is null.");
                return BadRequest(new { message = "Leave data is required." });
            }

            try
            {
                Console.WriteLine("[DEBUG] CreateEmployeeApplyLeave Request:");
                Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(request));

                string submittedBy = User.Identity?.IsAuthenticated == true
                    ? User.FindFirstValue(ClaimTypes.NameIdentifier)
                      ?? User.Identity?.Name
                      ?? User.FindFirstValue(ClaimTypes.Email)
                      ?? "System"
                    : "TestUser";

                Console.WriteLine($"[DEBUG] SubmittedBy resolved as: {submittedBy}");

                var response = await _employeeLeaveService.CreateEmployeeApplyLeave(request);

                Console.WriteLine("[DEBUG] Employee Leave Created Successfully:");
                Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(response));

                return Ok(new
                {
                    status = 201,
                    message = "Employee Leave Applied Successfully",
                    data = response
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] CreateEmployeeApplyLeave failed:");
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);
                if (ex.InnerException != null)
                {
                    Console.WriteLine("[INNER EXCEPTION]");
                    Console.WriteLine(ex.InnerException.Message);
                    Console.WriteLine(ex.InnerException.StackTrace);
                }

                return StatusCode(500, new
                {
                    message = "Something went wrong. Please try again later.",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEmployeeAppliedLeave()
        {
            try
            {
                var employeeAppliedLeave = await _employeeLeaveService.GetAllEmployeeLeaves();

                Console.WriteLine($"[DEBUG] Fetched {employeeAppliedLeave?.Count ?? 0} employee leave records.");

                return Ok(new
                {
                    statusCode = 200,
                    message = "Employee Leaves Fetched Successfully",
                    data = employeeAppliedLeave
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetAllEmployeeAppliedLeave failed:");
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);
                if (ex.InnerException != null)
                {
                    Console.WriteLine("[INNER EXCEPTION]");
                    Console.WriteLine(ex.InnerException.Message);
                    Console.WriteLine(ex.InnerException.StackTrace);
                }

                return StatusCode(500, new
                {
                    message = "Error retrieving Employee leaves",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

        [HttpGet("employee/{employeeId}")]
        public async Task<IActionResult> GetLeavesByEmployeeId(int employeeId)
        {
            try
            {
                var leaves = await _employeeLeaveService.GetLeavesByEmployeeId(employeeId);

                if (leaves == null || leaves.Count == 0)
                {
                    return NotFound(new { message = $"No leaves found for employee ID {employeeId}" });
                }

                Console.WriteLine($"[DEBUG] Fetched {leaves.Count} leaves for employee ID {employeeId}.");

                return Ok(new
                {
                    statusCode = 200,
                    message = $"Leaves fetched successfully for employee ID {employeeId}",
                    data = leaves
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetLeavesByEmployeeId failed for EmployeeId {employeeId}:");
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);
                if (ex.InnerException != null)
                {
                    Console.WriteLine("[INNER EXCEPTION]");
                    Console.WriteLine(ex.InnerException.Message);
                    Console.WriteLine(ex.InnerException.StackTrace);
                }

                return StatusCode(500, new
                {
                    message = "Error retrieving leaves for the employee",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

        // ✅ NEW ENDPOINT — Get Leave by ApplyLeaveId
        [HttpGet("leave/{applyLeaveId}")]
        public async Task<IActionResult> GetLeaveByApplyLeaveId(int applyLeaveId)
        {
            try
            {
                var leaveDetails = await _employeeLeaveService.GetAllEmployeeApplyLeavesById(applyLeaveId);

                if (leaveDetails == null || leaveDetails.Count == 0)
                {
                    return NotFound(new { message = $"No leave found with ApplyLeaveId {applyLeaveId}" });
                }

                Console.WriteLine($"[DEBUG] Fetched {leaveDetails.Count} records for ApplyLeaveId {applyLeaveId}.");

                return Ok(new
                {
                    statusCode = 200,
                    message = $"Leave details fetched successfully for ApplyLeaveId {applyLeaveId}",
                    data = leaveDetails
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetLeaveByApplyLeaveId failed for ApplyLeaveId {applyLeaveId}:");
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);
                if (ex.InnerException != null)
                {
                    Console.WriteLine("[INNER EXCEPTION]");
                    Console.WriteLine(ex.InnerException.Message);
                    Console.WriteLine(ex.InnerException.StackTrace);
                }

                return StatusCode(500, new
                {
                    message = "Error retrieving leave details",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }
    }
}
