using HIT.BLL.Interfaces.SalaryStruct;
using HIT.Common.DTOs.SalaryStruct;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.API.Controllers.SalaryStruct
{
    [ApiController]
    [Route("api/[controller]")]
    public class DynamicSalaryRuleController : ControllerBase
    {
        private readonly IDynamicSalaryRuleService _service;
        private readonly ILogger<DynamicSalaryRuleController> _logger;

        public DynamicSalaryRuleController(IDynamicSalaryRuleService service, ILogger<DynamicSalaryRuleController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // ================================
        // Create Rule
        // ================================
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DynamicComponentSalaryRuleRequest request)
        {
            try
            {
                var result = await _service.CreateFullRuleAsync(request);
                return Ok(new
                {
                    Status = true,
                    Message = "Dynamic Salary Rule created successfully",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating Dynamic Salary Rule");
                return StatusCode(500, new
                {
                    Status = false,
                    Message = ex.Message
                });
            }
        }

        // ================================
        // Update Rule
        // ================================
        [HttpPut("{ruleId:int}")]
        public async Task<IActionResult> Update(int ruleId, [FromBody] DynamicComponentSalaryRuleRequest request)
        {
            try
            {
                var result = await _service.UpdateFullRuleAsync(ruleId, request);
                return Ok(new
                {
                    Status = true,
                    Message = "Dynamic Salary Rule updated successfully",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating Dynamic Salary Rule with ID {RuleId}", ruleId);
                return StatusCode(500, new
                {
                    Status = false,
                    Message = ex.Message
                });
            }
        }

        // ================================
        // Get All Rules
        // ================================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _service.GetAllAsync();

                if (result == null || !result.Any())
                {
                    return Ok(new
                    {
                        Status = false,
                        Message = "No Dynamic Salary Rules found for this company",
                    });
                }

                return Ok(new
                {
                    Status = true,
                    Message = "Dynamic Salary Rules retrieved successfully",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all Dynamic Salary Rules");
                return StatusCode(500, new
                {
                    Status = false,
                    Message = "An unexpected error occurred while fetching Dynamic Salary Rules"
                });
            }
        }
        // ================================
        // Get Rule By ID
        // ================================
        [HttpGet("{ruleId:int}")]
        public async Task<IActionResult> GetById(int ruleId)
        {
            try
            {
                var result = await _service.GetByIdAsync(ruleId);
                if (result == null)
                    return
NotFound(new
{
    Status = false,
    Message = $"Dynamic Salary Rule with ID {ruleId} not found"
});

                return Ok(new
                {
                    Status = true,
                    Message = "Dynamic Salary Rule retrieved successfully",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching Dynamic Salary Rule with ID {RuleId}", ruleId);
                return StatusCode(500, new
                {
                    Status = false,
                    Message = ex.Message
                });
            }
        }
    }
}