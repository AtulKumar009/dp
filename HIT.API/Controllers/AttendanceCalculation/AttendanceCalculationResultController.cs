using HIT.BLL.Interfaces.AttendanceCalculation;
using HIT.BLL.Services.AttendanceCalculation;
using HIT.Common.DTOs.Policy.AttendancePolicy;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace HIT.API.Controllers.AttendanceCalculation
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttendanceCalculationResultController : ControllerBase
    {
        private readonly IAttendanceCalculationResultService _calculationService;

        public AttendanceCalculationResultController(IAttendanceCalculationResultService calculationService)
        {
            _calculationService = calculationService;
        }
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] AttendanceCalculationRequest request)
        {
            if (request == null)
                return BadRequest(new { StatusCode = 400, Message = "Invalid request payload" });

            try
            {
                // Create the result
                int resultId = await _calculationService.CreateAttendanceCalculationResultAsync(request);

                // Fetch the full object immediately
                var fullResult = await _calculationService.GetAttendanceCalculationResultByIdAsync(resultId);

                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Attendance calculation result created successfully",
                    Response = fullResult
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { StatusCode = 401, Message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Message = "An error occurred while creating attendance calculation result",
                    Error = ex.Message
                });
            }
        }
        // Get a single attendance calculation result by ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                return BadRequest(new { StatusCode = 400, Message = "Invalid ID" });

            try
            {
                var result = await _calculationService.GetAttendanceCalculationResultByIdAsync(id);

                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Attendance calculation result fetched successfully",
                    Response = result
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { StatusCode = 401, Message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { StatusCode = 404, Message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Message = "An error occurred while fetching attendance calculation result",
                    Error = ex.Message
                });
            }
        }
        [HttpGet("employee/{employeeId}")]
        public async Task<IActionResult> GetByEmployeeId(int employeeId)
        {
            if (employeeId <= 0)
                return BadRequest(new { StatusCode = 400, Message = "Invalid employee ID" });

            try
            {
                var result = await _calculationService.GetAttendanceCalculationResultByEmployeeIdAsync(employeeId);

                if (result == null)
                    return NotFound(new { StatusCode = 404, Message = $"Attendance calculation for EmployeeId {employeeId} not found." });

                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Attendance calculation fetched successfully",
                    Response = result
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { StatusCode = 401, Message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Message = "An error occurred while fetching attendance calculation",
                    Error = ex.Message
                });
            }
        }

        // Get all attendance calculation results
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var results = await _calculationService.GetAllAttendanceCalculationResultsAsync();

                return Ok(new
                {
                    StatusCode = 200,
                    Message = "All attendance calculation results fetched successfully",
                    Response = results
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { StatusCode = 401, Message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Message = "An error occurred while fetching all attendance calculation results",
                    Error = ex.Message
                });
            }
        }
    }
}
