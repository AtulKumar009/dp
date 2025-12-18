using HIT.BLL.Interfaces.ShiftMapping;
using HIT.Common.DTOs.ShiftMapping;
using Microsoft.AspNetCore.Mvc;
using Stripe;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.API.Controllers.ShiftMapping
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShiftMappingController : ControllerBase
    {
        private readonly IEmployeeShiftMappingService _shiftMappingService;

        public ShiftMappingController(IEmployeeShiftMappingService shiftMappingService)
        {
            _shiftMappingService = shiftMappingService;
        }

        // ==========================
        // Assign shift to employee
        // ==========================
        [HttpPost("assign")]
        public async Task<IActionResult> AssignShift([FromBody] EmployeeShiftMappingRequest request)
        {
            try
            {
                var result = await _shiftMappingService.AssignShiftAsync(request);
                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Shift assigned successfully",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    StatusCode = 400,
                    Message = $"Failed to assign shift: {ex.Message}"
                });
            }
        }

        // ==========================
        // Get mapping by ID
        // ==========================
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var mapping = await _shiftMappingService.GetByIdAsync(id);
                if (mapping == null)
                    return NotFound(new
                    {
                        StatusCode = 404,
                        Message = "Shift mapping not found"
                    });

                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Shift mapping fetched successfully",
                    Data = mapping
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    StatusCode = 400,
                    Message = $"Error fetching shift mapping: {ex.Message}"
                });
            }
        }

        // ==========================
        // Get mappings by employee
        // ==========================
        [HttpGet("employee/{employeeId:int}")]
        public async Task<IActionResult> GetByEmployee(int employeeId)
        {
            try
            {
                var mappings = await _shiftMappingService.GetByEmployeeAsync(employeeId);
                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Shift mappings fetched successfully",
                    Data = mappings
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    StatusCode = 400,
                    Message = $"Error fetching shift mappings: {ex.Message}"
                });
            }
        }

        // ==========================
        // Get all mappings
        // ==========================
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var mappings = await _shiftMappingService.GetAllAsync();
                return Ok(new
                {
                    StatusCode = 200,
                    Message = "All shift mappings fetched successfully",
                    Data = mappings
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    StatusCode = 400,
                    Message = $"Error fetching shift mappings: {ex.Message}"
                });
            }
        }

        [HttpGet("export")]
        public async Task<IActionResult> Export()
        {
            try
            {
                var file = await _shiftMappingService.ExportShiftMappingsAsync();

                return File(
                    file,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "ShiftMappings.xlsx"
                );
            }
            catch (Exception ex)
            {
                // Return a clean JSON message to the client
                return BadRequest(new
                {
                    Message = "Failed to export shift mappings.",
                    Error = ex.Message
                });
            }
        }
        [HttpPost("import-shift-mapping")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Import(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new
                {
                    Message = "No file uploaded."
                });
            }

            using var stream = file.OpenReadStream();
            var result = await _shiftMappingService.ImportShiftMappingsAsync(stream);

            if (result.ImportedRows == 0)
            {
                return BadRequest(new
                {
                    Message = "No shift mappings were imported.",
                    Data = result
                });
            }

            if (result.SkippedRows > 0)
            {
                return Ok(new
                {
                    Message = "Shift mappings imported with some errors.",
                    Data = result
                });
            }

            return Ok(new
            {
                Message = "Shift mappings imported successfully.",
                Data = result
            });
        }

    }
}
