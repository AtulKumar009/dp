using HIT.BLL.Interfaces.PF;
using HIT.Common.DTOs.PF.ContributionRule;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.API.Controllers.PF
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContributionRuleController : ControllerBase
    {
        private readonly IContributionRuleService _contributionRuleService;

        public ContributionRuleController(IContributionRuleService contributionRuleService)
        {
            _contributionRuleService = contributionRuleService;
        }

        /// <summary>
        /// Create a new Contribution Rule
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ContributionRuleRequest request)
        {
            try
            {
                var createdRule = await _contributionRuleService.CreateContributionRuleAsync(request);

                return StatusCode(StatusCodes.Status201Created, new
                {
                    StatusCode = StatusCodes.Status201Created,
                    Message = "Contribution rule created successfully",
                    Response = createdRule
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = $"Error creating contribution rule: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Get Contribution Rule by Id
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _contributionRuleService.GetContributionRuleByIdAsync(id);

                if (result == null)
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = $"Contribution rule with Id {id} not found"
                    });

                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Contribution rule retrieved successfully",
                    Response = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = $"Error retrieving contribution rule: {ex.Message}"
                });
            }
        }
        /// <summary>
        /// Update an existing Contribution Rule (partial update supported)
        /// </summary>
        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ContributionRuleUpdateRequest request)
        {
            try
            {
                if (request == null)
                    return BadRequest("Update request cannot be null");

                var updatedRule = await _contributionRuleService.UpdateContributionRuleAsync(id, request);

                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Contribution rule updated successfully",
                    Response = updatedRule
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = $"Error updating contribution rule: {ex.Message}"
                });
            }
        }


        /// <summary>
        /// Get all Contribution Rules
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _contributionRuleService.GetAllContributionRulesAsync();

                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = result.Count == 0
                        ? "No contribution rules found"
                        : "Contribution rules retrieved successfully",
                    Response = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = $"Error retrieving contribution rules: {ex.Message}"
                });
            }
        }
    }
}
