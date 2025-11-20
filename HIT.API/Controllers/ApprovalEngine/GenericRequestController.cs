
using HIT.BLL.Interfaces.ApprovalEngine;
using HIT.Common.DTOs.ApprovalEngine;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HIT.API.Controllers.ApprovalEngine
{
    [ApiController]
    [Route("api/[controller]")]
    public class GenericRequestController : ControllerBase
    {
        private readonly IGenericRequestService _genericRequestService;

        public GenericRequestController(IGenericRequestService genericRequestService)
        {
            _genericRequestService = genericRequestService;
        }
        [HttpGet("by-employee/{employeeId}")]
        public async Task<IActionResult> GetRequestsByEmployeeId(int employeeId)
        {
            try
            {
                var result = await _genericRequestService.GetRequestsByEmployeeIdAsync(employeeId);
                return Ok(new
                {
                    status = 200,
                    message = "Requests fetched successfully",
                    data = result
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetRequestsByEmployeeId: {ex.Message}");
                return StatusCode(500, new
                {
                    message = "Something went wrong. Please try again later.",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateGenericRequestAsync([FromBody] GenericRequestMasterRequest request)
        {
            if (request == null)
            {
                return BadRequest(new { Message = "Invalid request data" });
            }
            try
            {
                string EmployeeId = User.Identity?.IsAuthenticated == true
                   ? User.FindFirstValue(ClaimTypes.NameIdentifier)
                     ?? User.Identity?.Name
                     ?? User.FindFirstValue(ClaimTypes.Email)
                     ?? "System"
                   : "TestUser";

             

                var result = await _genericRequestService.CreateGenericRequestAsync(request);

                return Ok(new
                {
                    status = 201,
                    message = "Generic Request is submitted successfully",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Something went wrong. Please try again later.",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult>GetAllGenericRequest()
        {
            try
            {
                var genericRequest = await _genericRequestService.GetAllGenericRequestsAsync();
                return Ok(new
                {
                    statusCode = 200,
                    message = "generic Request Fetch succesfully Fetched Successfully",
                    data = genericRequest
                });
            }
            catch (Exception ex)
            {
               

                return StatusCode(500, new
                {
                    message = "Error retrieving Generic Request leaves",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }

        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetGenericRequestById(int id)
        {
            try
            {
                var result = await _genericRequestService.GetGenericRequestByIdAsync(id);
                if (result == null)
                {
                    return NotFound(new { status = 404, message = "Generic request not found" });
                }
                return Ok(new
                {
                    status = 200,
                    message = "Generic request fetched successfully",
                    data = result
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetGenericRequestById: {ex.Message}");
                return StatusCode(500, new
                {
                    message = "Something went wrong. Please try again later.",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }
    }
}
