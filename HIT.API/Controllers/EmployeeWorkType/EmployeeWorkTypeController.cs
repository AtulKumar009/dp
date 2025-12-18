using HIT.BLL.Exceptions;
using HIT.BLL.Interfaces.Policy.Work_Type;
using HIT.Common.DTOs.Policy.Work_Type;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers.EmployeeWorkType
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeWorkTypeController : ControllerBase
    {
        private readonly IEmployeeWorkTypeService _service;
        private readonly ILogger<EmployeeWorkTypeController> _logger;

        public EmployeeWorkTypeController(
            IEmployeeWorkTypeService service,
            ILogger<EmployeeWorkTypeController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // ====================================================================
        // 🚀 CREATE
        // ====================================================================
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EmployeeWorkTypeRequest request)
        {
            try
            {
                var result = await _service.CreateAsync(request);

                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Employee work type created successfully.",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Create failed.");

                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Message = ex.Message,
                    
                });
            }
        }

        // ====================================================================
        // 🚀 UPDATE
        // ====================================================================
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] EmployeeWorkTypeUpdateRequest request)
        {
            try
            {
                var result = await _service.UpdateAsync(request);

                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Employee work type updated successfully.",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Update failed.");

                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Message = ex.Message,
                    
                });
            }
        }

        // ====================================================================
        // 🚀 DELETE
        // ====================================================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _service.DeleteAsync(id);

                if (!result)
                {
                    return NotFound(new
                    {
                        StatusCode = 404,
                        Message = "Record not found.",
                      
                    });
                }

                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Employee work type deleted successfully.",
                    Data = (object)null
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Delete failed.");

                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Message = ex.Message,
                   
                });
            }
        }

        // ====================================================================
        // 🚀 GET BY ID
        // ====================================================================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _service.GetByIdAsync(id);

                if (result == null)
                {
                    return NotFound(new
                    {
                        StatusCode = 404,
                        Message = "Record not found.",
                       
                    });
                }

                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Success.",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetById failed.");

                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Message = ex.Message,
                    
                });
            }
        }

        // ====================================================================
        // 🚀 GET ALL
        // ====================================================================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _service.GetAllAsync();

                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Success.",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetAll failed.");

                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Message = ex.Message,
                   
                });
            }
        }
        public class EmployeeWorkTypeImportRequest
        {
            public IFormFile File { get; set; }
        }
        // ====================================================================
        // 🚀 EXPORT
        [HttpGet("export-work-types")]
        public async Task<IActionResult> ExportWorkTypes()
        {
            try
            {
                var exportResult = await _service.ExportEmployeeWorkTypesAsync();

                if (exportResult.FileContent != null && exportResult.FileContent.Length > 0)
                {
                    // Return Excel file
                    return File(
                        exportResult.FileContent,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "EmployeeWorkTypes.xlsx"
                    );
                }
                else
                {
                    // No file content, return messages from service
                    return BadRequest(new
                    {
                        Messages = exportResult.Messages.Count > 0
                            ? exportResult.Messages
                            : new List<string> { "❌ Export failed. No data available." }
                    });
                }
            }
            catch (Exception ex)
            {
                // Catch unexpected errors and return a friendly message
                return StatusCode(500, new
                {
                    Messages = new List<string>
            {
                $"❌ An unexpected error occurred during export: {ex.Message}"
            }
                });
            }
        }


        // ====================================================================
        // 🚀 IMPORT
        // ====================================================================
        [HttpPost("import")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> ImportEmployeeWorkTypes([FromForm] EmployeeWorkTypeImportRequest request)
        {
            if (request.File == null || request.File.Length == 0)
            {
                _logger.LogWarning("No file uploaded for EmployeeWorkType import.");
                return BadRequest(new { success = false, message = "No file uploaded." });
            }

            try
            {
                using var ms = new MemoryStream();
                await request.File.CopyToAsync(ms);
                ms.Position = 0;

                var result = await _service.ImportEmployeeWorkTypesAsync(ms);

                _logger.LogInformation("EmployeeWorkType Excel import completed. Result: {Message}", result);

                return Ok(new
                {
                    success = true,
                    message = result
                });
            }
            catch (PolicyException ex)
            {
                _logger.LogError(ex, "Business validation error during EmployeeWorkType import.");
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during EmployeeWorkType import.");
                return StatusCode(500, new
                {
                    success = false,
                    message = "Internal server error while importing Employee Work Types."
                });
            }
        }
    }
}
