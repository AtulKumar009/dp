using HIT.BLL.Interfaces.Expenses;
using HIT.Common.DTOs.Expenses;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace HIT.API.Controllers.Expenses
{
    [ApiController]
    [Route("api/[controller]")]
    public class HeaderController : ControllerBase
    {
        private readonly IHeaderService _headerService;

        public HeaderController(IHeaderService headerService)
        {
            _headerService = headerService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetHeaderById(int id)
        {
            try
            {
                var header = await _headerService.GetHeaderByIdAsync(id);
                if (header == null)
                    return NotFound(new { statusCode = 404, message = "Header not found", response = (HeadersResponse?)null });

                return Ok(new { statusCode = 200, message = "Header retrieved successfully", response = header });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { statusCode = 500, message = $"Error retrieving header: {ex.Message}", response = (HeadersResponse?)null });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllHeaders()
        {
            try
            {
                var headers = await _headerService.GetAllHeadersAsync();
                return Ok(new { statusCode = 200, message = "Headers retrieved successfully", response = headers });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { statusCode = 500, message = $"Error retrieving headers: {ex.Message}", response = (object?)null });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateHeader([FromBody] HeadersRequest request)
        {
            try
            {
                var header = await _headerService.CreateHeaderAsync(request);
                return Ok(new { statusCode = 200, message = "Header created successfully", response = header });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { statusCode = 400, message = ex.Message, response = (HeadersResponse?)null });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { statusCode = 401, message = ex.Message, response = (HeadersResponse?)null });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { statusCode = 500, message = $"Error creating header: {ex.Message}", response = (HeadersResponse?)null });
            }
        }
        [HttpGet("employee/{employeeId}")]
        public async Task<IActionResult> GetHeadersByEmployeeId(int employeeId)
        {
            try
            {
                var headers = await _headerService.GetHeadersByEmployeeIdAsync(employeeId);
                return Ok(new
                {
                    statusCode = 200,
                    message = "Headers retrieved successfully",
                    response = headers
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    statusCode = 500,
                    message = $"Error retrieving headers for employee: {ex.Message}",
                    response = (object?)null
                });
            }
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateHeader(int id, [FromBody] HeadersRequest request)
        {
            try
            {
                // Your existing update call
                await _headerService.UpdateHeaderAsync(id, request);

                // Optionally: fetch and return the updated object for confirmation
                var updatedHeader = await _headerService.GetHeaderByIdAsync(id);

                return Ok(new
                {
                    statusCode = 200,
                    message = "Header updated successfully",
                    response = updatedHeader // send DTO, or a mapped view model
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { statusCode = 400, message = ex.Message, response = (object?)null });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { statusCode = 401, message = ex.Message, response = (object?)null });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { statusCode = 500, message = $"Error updating header: {ex.Message}", response = (object?)null });
            }
        }

    }
}
