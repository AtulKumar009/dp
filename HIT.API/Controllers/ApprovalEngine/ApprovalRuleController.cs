using HIT.BLL.Interfaces.ApprovalEngine;
using HIT.Common.DTOs.ApprovalEngine;
using HIT.DAL.Interfaces.ApplyLeave;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers.ApprovalEngine
{
    [ApiController]
    [Route("api/[controller]")]

    public class ApprovalRuleController :ControllerBase
    {

        private readonly IApprovalRuleService _approvalRule;

        public ApprovalRuleController(IApprovalRuleService approvalRuleService)
        {
            _approvalRule = approvalRuleService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateApprovalRuleAsync([FromBody] ApprovalRuleRequest request)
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
                var result = await _approvalRule.CreateApprovalRuleAsync(request);
                return Ok(new
                {
                    status = 201,
                    message = "Approval rule is generated successfully",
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
        public async Task<IActionResult> GetAllApprovalRuleAsync()
        {
            try
            {
                var result = await _approvalRule.GetAllAprovalRuleAsync();
                return Ok(new
                {
                    status = 200,
                    message = "Approval rules retrieved successfully",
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
