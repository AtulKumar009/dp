using HIT.BLL.Interfaces.SalaryCalculation;
using HIT.Common.DTOs.SalaryCalculation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace HIT.API.Controllers.SalaryCalculation
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalaryCalculationTypeConfigController : ControllerBase
    {
        private readonly ISalaryCalculationTypeConfigService _service;
        private readonly ILogger<SalaryCalculationTypeConfigController> _logger;

        public SalaryCalculationTypeConfigController(
            ISalaryCalculationTypeConfigService service,
            ILogger<SalaryCalculationTypeConfigController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // ---------------- GET CONFIG BY COMPANY ----------------
        [HttpGet("company")]
        public async Task<IActionResult> Get()
        {
            try
            {
                var data = await _service.GetByCompanyIdAsync();

                return Ok(new
                {
                    statusCode = 200,
                    message = "Salary calculation configuration fetched successfully.",
                    data
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    statusCode = 404,
                    message = ex.Message
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    statusCode = 401,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching salary calculation config");

                return StatusCode(500, new
                {
                    statusCode = 500,
                    message = ex.Message // service already returns a clean message
                });
            }
        }

        // ---------------- CREATE OR UPDATE CONFIG ----------------
        [HttpPost("save")]
        public async Task<IActionResult> CreateOrUpdate([FromBody] SalaryCalculationTypeConfigDto dto)
        {
            try
            {
                var result = await _service.CreateOrUpdateAsync(dto);

                return Ok(new
                {
                    statusCode = 200,
                    message = result.Id == 0
                        ? "Salary calculation type created successfully."
                        : "Salary calculation type updated successfully.",
                    data = result
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    statusCode = 400,
                    message = ex.Message
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    statusCode = 404,
                    message = ex.Message
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    statusCode = 401,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while saving salary calculation config");

                return StatusCode(500, new
                {
                    statusCode = 500,
                    message = ex.Message // service already throws user-safe msg
                });
            }
        }
        // ---------------- DELETE CONFIG ----------------
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _service.DeleteAsync(id);

                return Ok(new
                {
                    statusCode = 200,
                    message = "Salary calculation configuration deleted successfully.",
                    data = deleted
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    statusCode = 400,
                    message = ex.Message
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    statusCode = 404,
                    message = ex.Message
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    statusCode = 401,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting salary calculation config");

                return StatusCode(500, new
                {
                    statusCode = 500,
                    message = ex.Message
                });
            }
        }
    }
}
