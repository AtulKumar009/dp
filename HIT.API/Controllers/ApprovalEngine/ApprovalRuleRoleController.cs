using HIT.BLL.Interfaces.ApprovalEngine;
using HIT.Common.DTOs.ApprovalEngine;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers.ApprovalEngine
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApprovalRuleRoleController :ControllerBase
    {
        private readonly IApprovalRuleRoleService _approvalRuleRoleService;

        public ApprovalRuleRoleController(IApprovalRuleRoleService approvalRuleRoleService)
        {
            _approvalRuleRoleService = approvalRuleRoleService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateApprovalRuleRoleAsync([FromBody] ApprovalRuleRoleRequest request)
        {
            if (request == null)
            {
                return BadRequest(new
                {
                    message = "Invalid Request data"
                });
            }
            try
            {
                var result = await _approvalRuleRoleService.CreateApprovalRuleRoleAsync(request);
                return Ok(new
                {
                    status = 201,
                    message = "Approval rule role is generated successfully",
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
        public async Task<IActionResult> GetAllApprovalRuleRoleAsync()
        {
            try
            {
                var result = await _approvalRuleRoleService.GetAllAprovalRuleAsync() ;
                return Ok(new
                {
                    status = 200,
                    message = "Approval rule roles retrieved successfully",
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
    }
}
