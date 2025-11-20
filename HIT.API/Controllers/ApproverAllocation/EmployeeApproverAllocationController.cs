using HIT.BLL.Exceptions;
using HIT.BLL.Interfaces.ApproverAllocation;
using HIT.Common.DTOs.ApproverAllocation;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers.ApproverAllocation
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeApproverAllocationController : ControllerBase
    {
        private readonly IEmployeeApproverAllocationService _service;
        private readonly ILogger<EmployeeApproverAllocationController> _logger;

        public EmployeeApproverAllocationController(
            IEmployeeApproverAllocationService service,
            ILogger<EmployeeApproverAllocationController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // ---------------------------------------------------------
        // CREATE
        // ---------------------------------------------------------
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] EmployeeApproverAllocationRequest request)
        {
            try
            {
                var result = await _service.CreateAsync(request);

                return Ok(new
                {
                    status = 200,
                    message = "Approver assigned successfully.",
                    data = result
                });
            }
            catch (ModuleSoftwareException ex)
            {
                return BadRequest(new
                {
                    status = 400,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in Create Approver Allocation.");
                return StatusCode(500, new
                {
                    status = 500,
                    message = "We couldn’t process this right now. Try again later."
                });
            }
        }

        // ---------------------------------------------------------
        // UPDATE
        // ---------------------------------------------------------
        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] EmployeeApproverAllocationRequest request)
        {
            try
            {
                var result = await _service.UpdateAsync(request);

                return Ok(new
                {
                    status = 200,
                    message = "Approver updated successfully.",
                    data = result
                });
            }
            catch (ModuleSoftwareException ex)
            {
                return BadRequest(new
                {
                    status = 400,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in Update Approver Allocation.");
                return StatusCode(500, new
                {
                    status = 500,
                    message = "We hit a snag while updating. Try again later."
                });
            }
        }

        // ---------------------------------------------------------
        // GET BY EMPLOYEE
        // ---------------------------------------------------------
        [HttpGet("employee/{employeeId}")]
        public async Task<IActionResult> GetByEmployeeId(int employeeId)
        {
            try
            {
                var result = await _service.GetByEmployeeIdAsync(employeeId);

                if (result == null)
                    return NotFound(new
                    {
                        status = 404,
                        message = "No approver found for this employee."
                    });

                return Ok(new
                {
                    status = 200,
                    message = "Approver retrieved successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in Get Approver by Employee.");
                return StatusCode(500, new
                {
                    status = 500,
                    message = "Something went wrong. Try again later."
                });
            }
        }

        // ---------------------------------------------------------
        // GET ALL FOR COMPANY
        // ---------------------------------------------------------
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _service.GetAllAsync();

                return Ok(new
                {
                    status = 200,
                    message = "Approver list retrieved successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in Get All Approver Allocations.");
                return StatusCode(500, new
                {
                    status = 500,
                    message = "Can’t fetch the list right now. Try again later."
                });
            }
        }

        // ---------------------------------------------------------
        // DEACTIVATE (SOFT DELETE)
        // ---------------------------------------------------------
        [HttpDelete("deactivate/{employeeId}")]
        public async Task<IActionResult> Deactivate(int employeeId)
        {
            try
            {
                var success = await _service.DeactivateAsync(employeeId);

                if (!success)
                    return NotFound(new
                    {
                        status = 404,
                        message = "No active approver found for this employee."
                    });

                return Ok(new
                {
                    status = 200,
                    message = "Approver deactivated successfully."
                });
            }
            catch (ModuleSoftwareException ex)
            {
                return BadRequest(new
                {
                    status = 400,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in Deactivate Approver Allocation.");
                return StatusCode(500, new
                {
                    status = 500,
                    message = "Couldn’t deactivate right now. Try again later."
                });
            }
        }
    }
}
