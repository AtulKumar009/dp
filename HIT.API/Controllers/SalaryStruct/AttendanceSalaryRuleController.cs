using DocumentFormat.OpenXml.Office2010.Excel;
using HIT.BLL.Interfaces.SalaryStruct;
using HIT.Common.DTOs.SalaryStruct;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace HIT.API.Controllers.SalaryStruct
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AttendanceSalaryRuleController : ControllerBase
    {
        private readonly IAttendanceSalaryRuleService _service;
        private readonly ILogger<AttendanceSalaryRuleController> _logger;

        public AttendanceSalaryRuleController(
            IAttendanceSalaryRuleService service,
            ILogger<AttendanceSalaryRuleController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // ------------------------------------------
        // CREATE
        // ------------------------------------------
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] AttendanceSalaryRuleRequest request)
        {
            try
            {
                _logger.LogInformation("Creating attendance salary rule...");

                var result = await _service.CreateAttendanceSalaryRuleAsync(request);

                return Ok(new
                {
                    success = true,
                    message = "Attendance salary rule created successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create attendance salary rule.");

                return StatusCode(500, new
                {
                    success = false,
                    message = "Failed to create attendance salary rule.",
                    error = ex.Message
                });
            }
        }

        // ------------------------------------------
        // UPDATE
        // ------------------------------------------
        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] AttendanceSalaryRuleRequest request)
        {
            try
            {
                _logger.LogInformation("Updating attendance salary rule with ID {Id}...", id);

                var updated = await _service.UpdateAttendanceSalaryRuleAsync(request, id);

                if (!updated)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Attendance salary rule not found."
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "Attendance salary rule updated successfully."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update attendance salary rule.");

                return StatusCode(500, new
                {
                    success = false,
                    message = "Failed to update attendance salary rule.",
                    error = ex.Message
                });
            }
        }

        // ------------------------------------------
        // GET BY ID
        // ------------------------------------------
        [HttpGet("get/{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var rule = await _service.GetAttendanceSalaryRuleByIdAsync(id);

                if (rule == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Attendance salary rule not found."
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "Record fetched successfully.",
                    data = rule
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to fetch attendanc salary rule with ID ={ id}");

                return StatusCode(500, new
                {
                    success = false,
                    message = "Failed to fetch attendance salary rule.",
                    error = ex.Message
                });
            }
        }

        // ------------------------------------------
        // GET ALL
        // ------------------------------------------
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var rules = await _service.GetAllAttendanceSalaryRuleAsync();

                return Ok(new
                {
                    success = true,
                    message = "Records fetched successfully.",
                    data = rules
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch all attendance salary rules.");

                return StatusCode(500, new
                {
                    success = false,
                    message = "Failed to fetch attendance salary rules.",
                    error = ex.Message
                });
            }
        }
    }
}