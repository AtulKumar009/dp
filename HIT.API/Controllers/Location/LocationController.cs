using HIT.BLL.Interfaces.Location;
using HIT.Common.DTOs.Location;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace HIT.API.Controllers.Location
{
    [ApiController]
    [Route("api/[controller]")]
    public class LocationController : ControllerBase
    {
        private readonly ILocationService _locationService;
        private readonly ILogger<LocationController> _logger;

        public LocationController(ILocationService locationService, ILogger<LocationController> logger)
        {
            _locationService = locationService;
            _logger = logger;
        }

        // Generic API response wrapper
        private IActionResult ApiResponse<T>(bool success, string message, T data, int statusCode)
        {
            return StatusCode(statusCode, new
            {
                Success = success,
                Message = message,
                Data = data
            });
        }

        // Overload for responses without data
        private IActionResult ApiResponse(bool success, string message, int statusCode)
        {
            return StatusCode(statusCode, new
            {
                Success = success,
                Message = message,
                Data = (object?)null
            });
        }

        [HttpPost]
        public async Task<IActionResult> CreateLocation([FromBody] LocationModelRequest request)
        {
            try
            {
                var response = await _locationService.CreateLocationAsync(request);
                return ApiResponse(true, "Location created successfully.", response, 201);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "CreateLocation validation failed.");
                return ApiResponse<LocationModelResponse>(false, ex.Message, null, 400);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "Unauthorized request to CreateLocation.");
                return ApiResponse<LocationModelResponse>(false, ex.Message, null, 401);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating location.");
                return ApiResponse(false, "Failed to create location.", 500);
            }
        }

        [HttpPut("{locationId:int}")]
        public async Task<IActionResult> UpdateLocation(int locationId, [FromBody] LocationModelRequest request)
        {
            try
            {
                var response = await _locationService.UpdateLocationAsync(locationId, request);
                return ApiResponse(true, "Location updated successfully.", response, 200);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "UpdateLocation not found.");
                return ApiResponse<LocationModelResponse>(false, ex.Message, null, 404);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "UpdateLocation validation failed.");
                return ApiResponse<LocationModelResponse>(false, ex.Message, null, 400);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "Unauthorized request to UpdateLocation.");
                return ApiResponse<LocationModelResponse>(false, ex.Message, null, 401);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating location.");
                return ApiResponse(false, "Failed to update location.", 500);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllLocations()
        {
            try
            {
                var result = await _locationService.GetAllLocationsAsync();
                return ApiResponse(true, "Locations retrieved successfully.", result, 200);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "Unauthorized request to GetAllLocations.");
                return ApiResponse<List<LocationModelResponse>>(false, ex.Message, null, 401);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving locations.");
                return ApiResponse(false, "Failed to retrieve locations.", 500);
            }
        }

        [HttpGet("{locationId:int}")]
        public async Task<IActionResult> GetLocationsById(int locationId)
        {
            try
            {
                var result = await _locationService.GetLocationsByIdAsync(locationId);
                return ApiResponse(true, "Location retrieved successfully.", result, 200);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "Unauthorized request to GetLocationsById.");
                return ApiResponse<List<LocationModelResponse>>(false, ex.Message, null, 401);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving location by id.");
                return ApiResponse(false, "Failed to retrieve location.", 500);
            }
        }

        [HttpGet("employee/{employeeId:int}")]
        public async Task<IActionResult> GetLocationsByEmployeeId(int employeeId)
        {
            try
            {
                var result = await _locationService.GetLocationsByEmployeeIdAsync(employeeId);
                return ApiResponse(true, "Locations retrieved successfully.", result, 200);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "Unauthorized request to GetLocationsByEmployeeId.");
                return ApiResponse<List<LocationModelResponse>>(false, ex.Message, null, 401);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving locations by employee id.");
                return ApiResponse(false, "Failed to retrieve locations.", 500);
            }
        }
    }
}
