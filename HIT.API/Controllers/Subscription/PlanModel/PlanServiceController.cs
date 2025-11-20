using HIT.BLL.Exceptions;
using HIT.BLL.Interfaces.Subscription.PlanModelInterface;
using HIT.Common.DTOs.Subscription.PlanModel;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.API.Controllers.Subscription.PlanModel
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlanServiceController : ControllerBase
    {
        private readonly IPlanService _planService;

        public PlanServiceController(IPlanService planService)
        {
            _planService = planService;
        }

        /// <summary>
        /// Create a new subscription plan
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ApiResponse<PlanResponse>>> CreatePlan([FromBody] PlanRequest planRequest)
        {
            try
            {
                var result = await _planService.CreatePlanResposne(planRequest);
                return StatusCode(201, new ApiResponse<PlanResponse>
                {
                    Success = true,
                    Message = "Plan created successfully",
                    Data = result
                });
            }
            catch (ModuleSoftwareException ex)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "An error occurred while creating plan"
                });
            }
        }

        /// <summary>
        /// Get all subscription plans
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<PlanResponse>>>> GetAllPlans()
        {
            try
            {
                var plans = await _planService.GetAllPlansAsync();
                return Ok(new ApiResponse<List<PlanResponse>>
                {
                    Success = true,
                    Message = plans.Count > 0 ? "Plans retrieved successfully" : "No plans found",
                    Data = plans
                });
            }
            catch (ModuleSoftwareException ex)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "An error occurred while retrieving plans"
                });
            }
        }

        /// <summary>
        /// Get plans by plan ID
        /// </summary>
        [HttpGet("{planId}")]
        public async Task<ActionResult<ApiResponse<List<PlanResponse>>>> GetPlansByPlanId(int planId)
        {
            try
            {
                var plans = await _planService.GetPlansByPlanIdAsync(planId);
                return Ok(new ApiResponse<List<PlanResponse>>
                {
                    Success = true,
                    Message = plans.Count > 0 ? "Plan retrieved successfully" : "Plan not found",
                    Data = plans
                });
            }
            catch (ModuleSoftwareException ex)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "An error occurred while retrieving plan"
                });
            }
        }

        /// <summary>
        /// Update a subscription plan
        /// </summary>
        [HttpPut("{planId}")]
        public async Task<ActionResult<ApiResponse<PlanResponse>>> UpdatePlan(int planId, [FromBody] PlanRequest planRequest)
        {
            try
            {
                var result = await _planService.UpdatePlanAsync(planId, planRequest);
                return Ok(new ApiResponse<PlanResponse>
                {
                    Success = true,
                    Message = "Plan updated successfully",
                    Data = result
                });
            }
            catch (ModuleSoftwareException ex)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "An error occurred while updating plan"
                });
            }
        }
    }

    /// <summary>
    /// Standard API response format
    /// </summary>
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
    }
}