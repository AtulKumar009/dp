using HIT.BLL.Exceptions;
using HIT.BLL.Interfaces.Leave_Policy;
using HIT.Common.DTOs.Leave_Policy;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers.Leave_Policy
{
    [ApiController]
    [Route("api/[controller]")]
    public class LeavePolicyController : ControllerBase
    {
        private readonly ILeavePolicyService _leavePolicyService;
        private readonly ILogger<LeavePolicyController> _logger;

        public LeavePolicyController(ILeavePolicyService leavePolicyService, ILogger<LeavePolicyController> logger)
        {
            _leavePolicyService = leavePolicyService;
            _logger = logger;
        }

        // Generic response structure
        private IActionResult Response<T>(T? data, string message = "Success", int code = 200)
        {
            return StatusCode(code, new
            {
                Code = code,
                Message = message,
                Data = data
            });
        }

        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> Create([FromBody] LeavePolicyCreateRequest request)
        {
            try
            {
                var result = await _leavePolicyService.CreateLeavePolicyAsync(request);
                return StatusCode(200, new
                {
                    Code = 200,
                    Message = "Leave policy created successfully",
                    Data = result
                });
            }
            catch (ModuleSoftwareException ex)
            {
                _logger.LogError(ex, "Create LeavePolicy failed.");
                return StatusCode(400, new
                {
                    Code = 400,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error creating LeavePolicy.");
                return StatusCode(500, new
                {
                    Code = 500,
                    Message = "Unexpected error occurred."
                });
            }
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _leavePolicyService.GetLeavePolicyByIdAsync(id);
                if (result == null)
                {
                    return StatusCode(404, new
                    {
                        Code = 404,
                        Message = "Leave policy not found."
                    });
                }

                return StatusCode(200, new
                {
                    Code = 200,
                    Message = "Leave policy retrieved successfully",
                    Data = result
                });
            }
            catch (ModuleSoftwareException ex)
            {
                _logger.LogError(ex, "Get LeavePolicy by ID failed.");
                return StatusCode(400, new
                {
                    Code = 400,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error retrieving LeavePolicy.");
                return StatusCode(500, new
                {
                    Code = 500,
                    Message = "Unexpected error occurred."
                });
            }
        }

        [HttpGet]
        [Route("all")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _leavePolicyService.GetAllLeavePoliciesAsync();
                return Response(result, "Leave policies retrieved successfully", 200);
            }
            catch (ModuleSoftwareException ex)
            {
                _logger.LogError(ex, "Get all LeavePolicies failed.");
                return Response<object>(null, ex.Message, 400);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error retrieving all LeavePolicies.");
                return Response<object>(null, "Unexpected error occurred.", 500);
            }
        }

        [HttpPut]
        [Route("update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] LeavePolicyCreateRequest request)
        {
            try
            {
                var result = await _leavePolicyService.UpdateLeavePolicyAsync(id, request);
                return Response(result, "Leave policy updated successfully", 200);
            }
            catch (ModuleSoftwareException ex)
            {
                _logger.LogError(ex, "Update LeavePolicy failed.");
                return Response<object>(null, ex.Message, 400);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error updating LeavePolicy.");
                return Response<object>(null, "Unexpected error occurred.", 500);
            }
        }

        [HttpPatch]
        [Route("status/{id}")]
        public async Task<IActionResult> UpdateStatus(int id, [FromQuery] bool isActive)
        {
            try
            {
                bool updated = await _leavePolicyService.UpdateLeavePolicyStatusAsync(id, isActive);
                if (!updated)
                    return Response<object>(null, "Failed to update leave policy status.", 400);

                return Response<object>(null, "Leave policy status updated successfully", 200);
            }
            catch (ModuleSoftwareException ex)
            {
                _logger.LogError(ex, "Update LeavePolicy status failed.");
                return Response<object>(null, ex.Message, 400);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error updating LeavePolicy status.");
                return Response<object>(null, "Unexpected error occurred.", 500);
            }
        }
    }
}
