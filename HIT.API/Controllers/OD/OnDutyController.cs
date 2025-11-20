using HIT.BLL.Interfaces.OD;
using HIT.Common.DTOs.OD;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace HIT.API.Controllers.OD
{
    [ApiController]
    [Route("api/[controller]")]
    public class OnDutyController : ControllerBase
    {
        private readonly IOnDutyService _onDutyService;
        private readonly ILogger<OnDutyController> _logger;

        public OnDutyController(IOnDutyService onDutyService, ILogger<OnDutyController> logger)
        {
            _onDutyService = onDutyService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOnDuty([FromBody] OnDutyRequest request)
        {
            _logger.LogInformation("CreateOnDuty: Request received");

            if (request == null)
            {
                _logger.LogWarning("CreateOnDuty: Request body is null");
                return BadRequest(new { message = "OnDuty data is required." });
            }

            try
            {
                _logger.LogInformation("CreateOnDuty: InDateTime={InDateTime}, OutDateTime={OutDateTime}, Reason={Reason}",
                    request.InDateTime, request.OutDateTime, request.Reason);

                var response = await _onDutyService.CreateonDutyAsync(request);

                _logger.LogInformation("CreateOnDuty: Successfully created OnDutyId={OnDutyId}", response.OnDutyID);

                return Ok(new
                {
                    status = 201,
                    message = "OnDuty request created successfully",
                    data = response
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateOnDuty: Failed with exception");

                return StatusCode(500, new
                {
                    message = "Something went wrong. Please try again later.",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOnDutyById(int id)
        {
            _logger.LogInformation("GetOnDutyById: Request received for OnDutyId={OnDutyId}", id);

            try
            {
                var result = await _onDutyService.GetOnDutyByIdAsync(id);

                if (result == null)
                {
                    _logger.LogWarning("GetOnDutyById: OnDuty not found for OnDutyId={OnDutyId}", id);
                    return NotFound(new { message = $"OnDuty record with ID {id} not found." });
                }

                _logger.LogInformation("GetOnDutyById: Successfully retrieved OnDutyId={OnDutyId}", id);

                return Ok(new
                {
                    status = 200,
                    message = "OnDuty record fetched successfully",
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetOnDutyById: Failed for OnDutyId={OnDutyId}", id);

                return StatusCode(500, new
                {
                    message = "Error fetching OnDuty record.",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOnDuty()
        {
            _logger.LogInformation("GetAllOnDuty: Request received");

            try
            {
                var result = await _onDutyService.GetAllOnDutyAsync();

                if (result == null)
                {
                    _logger.LogWarning("GetAllOnDuty: No records found");
                    return NotFound(new { message = "No OnDuty records found." });
                }

                _logger.LogInformation("GetAllOnDuty: Successfully retrieved {Count} records", result.Count);

                return Ok(new
                {
                    status = 200,
                    message = "OnDuty records fetched successfully",
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetAllOnDuty: Failed with exception");

                return StatusCode(500, new
                {
                    message = "Error fetching OnDuty records.",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }
    }
}
