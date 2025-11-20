using HIT.BLL.Interfaces.Employee;
using HIT.Common.DTOs.Employee;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace HIT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonalDetailsController : ControllerBase
    {
        private readonly IPersonalDetailsService _service;
        private readonly ILogger<PersonalDetailsController> _logger;

        public PersonalDetailsController(IPersonalDetailsService service, ILogger<PersonalDetailsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpPost("save")]
        public async Task<IActionResult> SavePersonalDetails([FromBody] EmployeePersonalDetailsRequest request)
        {
            _logger.LogInformation("POST api/PersonalDetails/save called with EmployeeId: {EmployeeId}", request?.EmployeeId);

            if (request == null || request.EmployeeId <= 0)
            {
                _logger.LogWarning("Invalid request data in SavePersonalDetails.");
                return BadRequest("Invalid personal details.");
            }

            try
            {
                var result = await _service.SavePersonalDetailsAsync(request);
                if (result)
                {
                    _logger.LogInformation("Personal details saved successfully for EmployeeId: {EmployeeId}", request.EmployeeId);
                    return Ok(request);
                }

                _logger.LogWarning("SavePersonalDetailsAsync returned false for EmployeeId: {EmployeeId}", request.EmployeeId);
                return StatusCode(500, "Something went wrong while saving.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while saving personal details for EmployeeId: {EmployeeId}", request.EmployeeId);
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        [HttpGet("{employeeId}")]
        public async Task<IActionResult> GetPersonalDetails(int employeeId)
        {

            if (employeeId <= 0)
            {
                _logger.LogWarning("Invalid EmployeeId received: {EmployeeId}", employeeId);
                return BadRequest("Invalid Employee ID.");
            }

            try
            {
                var data = await _service.GetPersonalDetailsAsync(employeeId);
                if (data != null)
                {
                    _logger.LogInformation("Personal details retrieved successfully for EmployeeId: {EmployeeId}", employeeId);
                    return Ok(data);
                }

                _logger.LogWarning("No personal details found for EmployeeId: {EmployeeId}", employeeId);
                return NotFound("Personal details not found.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving personal details for EmployeeId: {EmployeeId}", employeeId);
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdatePersonalDetails([FromBody] EmployeePersonalDetailsRequest request)
        {
            _logger.LogInformation("PUT api/PersonalDetails/update called with EmployeeId: {EmployeeId}", request?.EmployeeId);

            if (request == null || request.EmployeeId <= 0)
            {
                _logger.LogWarning("Invalid request data in UpdatePersonalDetails.");
                return BadRequest("Invalid personal details.");
            }

            try
            {
                var result = await _service.UpdatePersonalDetailsAsync(request);
                if (result)
                {
                    _logger.LogInformation("Personal details updated successfully for EmployeeId: {EmployeeId}", request.EmployeeId);
                    return Ok(request);
                }

                _logger.LogWarning("UpdatePersonalDetailsAsync returned false for EmployeeId: {EmployeeId}", request.EmployeeId);
                return StatusCode(500, "Something went wrong while updating.");
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Employee not found while updating details for EmployeeId: {EmployeeId}", request.EmployeeId);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating personal details for EmployeeId: {EmployeeId}", request.EmployeeId);
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        [HttpGet("export")]
        public async Task<IActionResult> ExportPersonalDetails()
        {
            _logger.LogInformation("GET api/PersonalDetails/export called.");

            try
            {
                var fileContent = await _service.ExportPersonalDetailsToExcelAsync();
                _logger.LogInformation("Exported personal details to Excel successfully.");
                return File(fileContent,
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            $"EmployeePersonalDetails_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting personal details to Excel.");
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        public class PersonalDetailsImportRequest
        {
            public IFormFile File { get; set; }
        }

        [HttpPost("import")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> ImportPersonalDetails([FromForm] PersonalDetailsImportRequest request)
        {
            _logger.LogInformation("POST api/PersonalDetails/import called.");

            if (request.File == null || request.File.Length == 0)
            {
                _logger.LogWarning("No file uploaded for import.");
                return BadRequest("No file uploaded.");
            }

            try
            {
                using var ms = new MemoryStream();
                await request.File.CopyToAsync(ms);
                var result = await _service.ImportPersonalDetailsFromExcelAsync(ms.ToArray());

                if (result)
                {
                    _logger.LogInformation("Personal details imported successfully from Excel.");
                    return Ok("Personal details imported successfully.");
                }

                _logger.LogWarning("ImportPersonalDetailsAsync returned false.");
                return StatusCode(500, "Something went wrong during import.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error importing personal details from Excel.");
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }
    }
}
