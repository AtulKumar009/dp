using HIT.BLL.Interfaces.ApprovalEngine;
using HIT.BLL.Services.ApprovalEngine;
using HIT.Common.DTOs.ApprovalEngine;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HIT.API.Controllers.ApprovalEngine
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApprovalMasterController :ControllerBase
    {
        private readonly IApprovalMasterService _approvalmasterservice;

        public ApprovalMasterController(IApprovalMasterService approvalmasterservice)
        {
            _approvalmasterservice = approvalmasterservice;
        }
        [HttpPut("update-status/{approvalId}")]
        public async Task<IActionResult> UpdateApprovalStatus(int approvalId, [FromBody] UpdateApprovalStatusRequest request)
        {
            try
            {
                var result = await _approvalmasterservice.UpdateApprovalStatusAsync(approvalId, request);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] UpdateApprovalStatus: {ex.Message}");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }
        [HttpGet("by-request-type/{requestTypeId}")]
        public async Task<IActionResult> GetApprovalsByRequestType(int requestTypeId)
        {
            try
            {
                var result = await _approvalmasterservice.GetApprovalsByRequestTypeAsync(requestTypeId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetApprovalsByRequestType: {ex.Message}");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }
        [HttpGet("by-employee/{employeeId}")]
        public async Task<IActionResult> GetApprovalsByEmployeeId(int employeeId)
        {
            try
            {
                var result = await _approvalmasterservice.GetApprovalsByEmployeeIdAsync(employeeId);
                return Ok(new
                {
                    status = 200,
                    message = "Approvals fetched successfully",
                    data = result
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetApprovalsByEmployeeId: {ex.Message}");
                return StatusCode(500, new
                {
                    message = "Something went wrong. Please try again later.",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateApprovalMasterAsync([FromBody] ApprovalMasterRequest request)
        {
           
            try
            {
                if (request == null)
                {
                    return BadRequest(new { Message = "Invalid request data" });

                }
                var result = await _approvalmasterservice.CreateApprovalMaster(request);
                return Ok(new
                {
                    status = 201,
                    message = "Approval master created successfully",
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
        public async Task<IActionResult>GetAllApprovalMaster()
        {
            try
            {
                var approvalMaster = await _approvalmasterservice.GetAllApprovalMastersByCompany();
                return Ok(new
                {
                    status = 200,
                    message = "Status Fetched Succesfully",
                    data = approvalMaster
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

        [HttpGet("by-approver/{approverId}")]
        public async Task<IActionResult> GetApprovalsByApproverId(int approverId)
        {
            try
            {
                var result = await _approvalmasterservice.GetApprovalsByApproversIDAsync(approverId);

                if (result == null || !result.Any())
                {
                    return NotFound(new
                    {
                        status = 404,
                        message = $"No approvals found for Approver ID: {approverId}"
                    });
                }

                return Ok(new
                {
                    status = 200,
                    message = "Approvals fetched successfully",
                    data = result
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetApprovalsByApproverId: {ex.Message}");
                return StatusCode(500, new
                {
                    message = "Something went wrong. Please try again later.",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }
        [HttpGet("leave-by-approver/{approverId}")]
        public async Task<IActionResult> GetLeaveRequestsByEmployee(int approverId)
        {
            try
            {
                var result = await _approvalmasterservice.GetAllLeaveRequestsByEmployeeIdAsync(approverId);

                if (result == null || !result.Any())
                    return NotFound(new { status = 404, message = "No leave requests found for this employee." });

                return Ok(new
                {
                    status = 200,
                    message = "Leave requests fetched successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetLeaveRequestsByEmployee: {ex.Message}");
                return StatusCode(500, new
                {
                    message = "Something went wrong. Please try again later.",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }
        [HttpGet("od-by-approver/{approverId}")]
        public async Task<IActionResult> GetOnDutyRequestsByApprover(int approverId)
        {
            var result = await _approvalmasterservice.GetAllOnDutyRequestsByApproverIdAsync(approverId);

            if (result == null || !result.Any())
                return NotFound(new { status = 404, message = "No On Duty requests found for this approver." });

            return Ok(new
            {
                status = 200,
                message = "On Duty requests fetched successfully.",
                data = result
            });
        }
        [HttpGet("advance-payment-by-approver/{approverId}")]
        public async Task<IActionResult> GetAdvancePaymentRequestsByApprover(int approverId)
        {
            var result = await _approvalmasterservice.GetAllAdvancePaymentRequestsByApproverIdAsync(approverId);

            if (result == null || !result.Any())
                return NotFound(new { status = 404, message = "No Advance Payment requests found for this approver." });

            return Ok(new
            {
                status = 200,
                message = "Advance Payment requests fetched successfully.",
                data = result
            });
        }
        [HttpGet("expense-by-approver/{approverId}")]
        public async Task<IActionResult> GetExpenseRequestsByApprover(int approverId)
        {
            var result = await _approvalmasterservice.GetAllExpenseRequestsByApproverIdAsync(approverId);

            if (result == null || !result.Any())
                return NotFound(new { status = 404, message = "No Expense requests found for this approver." });

            return Ok(new
            {
                status = 200,
                message = "Expense requests fetched successfully.",
                data = result
            });
        }
    }
}
