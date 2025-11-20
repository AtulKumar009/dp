using HIT.BLL.Interfaces.ESI;
using HIT.Common.DTOs.ESI;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.API.Controllers.ESI
{
    [Route("api/[controller]")]
    [ApiController]
    public class ESIRuleController : ControllerBase
    {
        private readonly IESIRuleService _esiRuleService;

        public ESIRuleController(IESIRuleService esiRuleService)
        {
            _esiRuleService = esiRuleService;
        }

        // GET: api/ESIRule
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var rules = await _esiRuleService.GetAllESIRulesAsync();
                return Ok(new
                {
                    StatusCode = 200,
                    Message = "ESI rules fetched successfully.",
                    Data = rules
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Message = "Error fetching ESI rules: " + ex.Message
                });
            }
        }

        // GET: api/ESIRule/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var rule = await _esiRuleService.GetESIRuleByIdAsync(id);
                if (rule == null)
                    return NotFound(new
                    {
                        StatusCode = 404,
                        Message = $"ESI rule with ID {id} not found."
                    });

                return Ok(new
                {
                    StatusCode = 200,
                    Message = "ESI rule fetched successfully.",
                    Data = rule
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Message = "Error fetching ESI rule: " + ex.Message
                });
            }
        }

        // POST: api/ESIRule
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ESIRuleRequest request)
        {
            try
            {
                if (request == null)
                    return BadRequest(new
                    {
                        StatusCode = 400,
                        Message = "Request body cannot be empty."
                    });

                var createdRule = await _esiRuleService.CreateESIRuleAsync(request);

                return CreatedAtAction(nameof(GetById), new { id = createdRule.RuleId }, new
                {
                    StatusCode = 201,
                    Message = "ESI rule created successfully.",
                    Data = createdRule
                });
            }
            catch (ArgumentException argEx)
            {
                return BadRequest(new
                {
                    StatusCode = 400,
                    Message = argEx.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Message = "Error creating ESI rule: " + ex.Message
                });
            }
        }
    }
}
