using HIT.BLL.Interfaces.BankDetailss;
using HIT.Common.DTOs.BankDetailss;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace HIT.API.Controllers.BankDetailss
{
    [ApiController]
    [Route("api/[controller]")]
    public class BankDetailsController : ControllerBase
    {
        private readonly IBankDetailService _service;
        private readonly ILogger<BankDetailsController> _logger;

        public BankDetailsController(IBankDetailService service, ILogger<BankDetailsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // 🏦 Create Bank Details
        [HttpPost("create")]
        public async Task<IActionResult> CreateBankDetails([FromBody] BankDetailsRequest request)
        {
            _logger.LogInformation("POST api/BankDetails/create called for EmployeeId: {EmployeeId}", request?.EmployeeId);

            if (request == null)
            {
                _logger.LogWarning("Invalid request payload for CreateBankDetails.");
                return BadRequest("Invalid bank details request.");
            }

            try
            {
                var result = await _service.CreateBankDetails(request);
                _logger.LogInformation("Bank details created successfully for EmployeeId: {EmployeeId}", request.EmployeeId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating bank details for EmployeeId: {EmployeeId}", request.EmployeeId);
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        // 🏦 Get All Bank Details
        [HttpGet("all")]
        public async Task<IActionResult> GetAllBankDetails()
        {
            _logger.LogInformation("GET api/BankDetails/all called.");

            try
            {
                var result = await _service.GetAllBankDetailsAsync();
                _logger.LogInformation("Fetched {Count} bank records successfully.", result.Count());
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all bank details.");
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        // 🏦 Get Bank Details by Employee
        [HttpGet("employee/{employeeId}")]
        public async Task<IActionResult> GetBankDetailsByEmployeeId(int employeeId)
        {
            _logger.LogInformation("GET api/BankDetails/employee/{EmployeeId} called.", employeeId);

            if (employeeId <= 0)
            {
                _logger.LogWarning("Invalid EmployeeId: {EmployeeId}", employeeId);
                return BadRequest("Invalid Employee ID.");
            }

            try
            {
                var result = await _service.GetBankDetaislByEmployeeId(employeeId);
                if (result == null || !result.Any())
                {
                    _logger.LogWarning("No bank details found for EmployeeId: {EmployeeId}", employeeId);
                    return NotFound("No bank details found for this employee.");
                }

                _logger.LogInformation("Bank details retrieved successfully for EmployeeId: {EmployeeId}", employeeId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching bank details for EmployeeId: {EmployeeId}", employeeId);
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        // 🏦 Update Bank Details
        [HttpPut("update/{bankDetailId}")]
        public async Task<IActionResult> UpdateBankDetails(int bankDetailId, [FromBody] BankDetailsUpdateRequest request)
        {
            _logger.LogInformation("PUT api/BankDetails/update/{BankDetailId} called.", bankDetailId);

            if (request == null || bankDetailId <= 0)
            {
                _logger.LogWarning("Invalid data for UpdateBankDetails, ID={BankDetailId}", bankDetailId);
                return BadRequest("Invalid request data.");
            }

            request.BankDetailId = bankDetailId;

            try
            {
                var result = await _service.UpdateBankDetails(request);
                if (result)
                {
                    _logger.LogInformation("Bank details updated successfully for ID: {BankDetailId}", bankDetailId);
                    return Ok(request);
                }

                _logger.LogWarning("UpdateBankDetailsAsync returned false for ID: {BankDetailId}", bankDetailId);
                return StatusCode(500, "Failed to update bank details.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating bank details for ID: {BankDetailId}", bankDetailId);
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        // 🧾 EXPORT to Excel
        [HttpGet("export")]
        public async Task<IActionResult> ExportBankDetailsToExcel()
        {
            _logger.LogInformation("GET api/BankDetails/export called.");

            try
            {
                var fileContent = await _service.ExportBankDetailsToExcelAsync();
                _logger.LogInformation("Exported bank details to Excel successfully.");
                return File(fileContent,
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            $"EmployeeBankDetails_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting bank details to Excel.");
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        // 📥 IMPORT from Excel
        public class BankDetailsImportRequest
        {
            public IFormFile File { get; set; }
        }

        [HttpPost("import")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> ImportBankDetails([FromForm] BankDetailsImportRequest request)
        {
            _logger.LogInformation("POST api/BankDetails/import called.");

            if (request.File == null || request.File.Length == 0)
            {
                _logger.LogWarning("No file uploaded for bank details import.");
                return BadRequest("No file uploaded.");
            }

            try
            {
                using var ms = new MemoryStream();
                await request.File.CopyToAsync(ms);
                var result = await _service.ImportBankDetailsFromExcelAsync(ms.ToArray());

                if (result)
                {
                    _logger.LogInformation("Bank details imported successfully from Excel.");
                    return Ok("Bank details imported successfully.");
                }

                _logger.LogWarning("ImportBankDetailsFromExcelAsync returned false.");
                return StatusCode(500, "Something went wrong during import.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error importing bank details from Excel.");
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }
    }
}
