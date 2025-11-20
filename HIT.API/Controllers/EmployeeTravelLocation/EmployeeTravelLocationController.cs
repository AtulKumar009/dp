using HIT.BLL.Interfaces.EmployeeTravelLocation;
using HIT.Common.DTOs.EmployeeTravelLocation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace HIT.API.Controllers.EmployeeTravelLocation
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EmployeeTravelLocationController : ControllerBase
    {
        private readonly IEmployeeTravelLocationService _travelService;
        private readonly ILogger<EmployeeTravelLocationController> _logger;

        public EmployeeTravelLocationController(
            IEmployeeTravelLocationService travelService,
            ILogger<EmployeeTravelLocationController> logger)
        {
            _travelService = travelService;
            _logger = logger;
        }
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] EmployeeTravelLocationRequest request)
        {
            try
            {
                int id = await _travelService.CreateEmployeeTravelLocationAsync(request);

                // Fetch the created record for full response (optional but recommended)
                var created = await _travelService.GetEmployeeTravelLocationByIdAsync(id);

                return Ok(new
                {
                    Success = true,
                    Message = "Employee travel location created successfully.",
                   
                    Data = created // include the new record data
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating employee travel location.");
                return StatusCode(500, new
                {
                    Success = false,
                    Message = $"Failed to create employee travel location: {ex.Message}"
                });
            }
        }
        [HttpGet("employee/{employeeId}")]
        public async Task<IActionResult> GetByEmployeeId(int employeeId)
        {
            try
            {
                var result = await _travelService.GetEmployeeTravelLocationsByEmployeeIdAsync(employeeId);
                return Ok(new
                {
                    Success = true,
                    Message = "Employee travel locations fetched successfully.",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching travel locations for employeeId {EmployeeId}.", employeeId);
                return StatusCode(500, new
                {
                    Success = false,
                    Message = $"Failed to fetch travel locations: {ex.Message}"
                });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _travelService.GetEmployeeTravelLocationByIdAsync(id);
                if (result == null) return NotFound(new
                {
                    Success = false,
                    Message = "Employee travel location not found.",
                });
                return Ok(new
                {
                    Success = true,
                    Message = "Employee travel location fetched successfully.",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching employee travel location by id {Id}.", id);
                return StatusCode(500, new
                {
                    Success = false,
                    Message = $"Failed to fetch travel location: {ex.Message}"
                });
            }
        }

        // Optionally: Endpoint to get ALL travel locations (if you intend to implement this)
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _travelService.GetAlEmployeeTravelLocationAsync();
                return Ok(new
                {
                    Success = true,
                    Message = "All employee travel locations fetched successfully.",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching all employee travel locations.");
                return StatusCode(500, new
                {
                    Success = false,
                    Message = $"Failed to fetch travel locations: {ex.Message}"
                });
            }
        }
        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTravelLocationRequest request)
        {
            try
            {
                bool success = await _travelService.UpdateEmployeeTravelLocationAsync(id, request);
                if (!success)
                    return NotFound(new { Success = false, Message = "Travel location not found." });

                // Fetch the updated record to return
                var updated = await _travelService.GetEmployeeTravelLocationByIdAsync(id);

                return Ok(new
                {
                    Success = true,
                    Message = "Travel location updated successfully.",
                    Data = updated
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating employee travel location.");
                return StatusCode(500, new { Success = false, Message = $"Failed to update travel location: {ex.Message}" });
            }
        }
    }
}
