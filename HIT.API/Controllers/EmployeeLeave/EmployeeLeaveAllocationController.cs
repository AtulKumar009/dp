using HIT.BLL.Interfaces.EmployeeLeave;
using HIT.Common.DTOs.EmployeeLeave;
using HIT.DAL.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers.EmployeeLeave
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeLeaveAllocationController : ControllerBase
    {
        private readonly IEmployeeLeaveAllocationService _service;
        private readonly ILogger<EmployeeLeaveAllocationController> _logger;

        public EmployeeLeaveAllocationController(
            IEmployeeLeaveAllocationService service,
            ILogger<EmployeeLeaveAllocationController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var allocations = await _service.GetAllAllocationsAsync();
                return Ok(new { success = true, message = "Allocations fetched successfully", data = allocations });
            }
            catch (EmployeeLeaveAllocationException ex)
            {
                _logger.LogWarning(ex, "No allocations found");
                return NotFound(new { success = false, message = ex.Message, data = new List<EmployeeLeaveAllocationResponse>() });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all allocations");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }

        // ===== GET BY EMPLOYEE =====
        [HttpGet("{employeeId:int}")]
        public async Task<IActionResult> GetByEmployee(int employeeId)
        {
            try
            {
                var allocations = await _service.GetAllocationsByEmployeeAsync(employeeId);
                return Ok(new { success = true, message = "Employee allocations fetched successfully", data = allocations });
            }
            catch (EmployeeLeaveAllocationException ex)
            {
                _logger.LogError(ex, "Error fetching allocations for EmployeeId {EmployeeId}", employeeId);
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        // ===== CREATE =====
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EmployeeLeaveAllocationRequest request)
        {
            if (request == null)
                return BadRequest(new { success = false, message = "Request body is empty" });

            try
            {
                var created = await _service.CreateAllocationAsync(request);
                return CreatedAtAction(nameof(GetByEmployee), new { employeeId = created.EmployeeId },
                    new { success = true, message = "Allocation created successfully", data = created });
            }
            catch (EmployeeLeaveAllocationException ex)
            {
                _logger.LogError(ex, "Error creating allocation for EmployeeId {EmployeeId}", request.EmployeeId);
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        // ===== UPDATE =====
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] EmployeeLeaveAllocationUpdateRequest request)
        {
            if (request == null)
                return BadRequest(new { success = false, message = "Request body is empty" });

            try
            {
                var updated = await _service.UpdateAllocationAsync(request);
                return Ok(new { success = true, message = "Allocation updated successfully", data = updated });
            }
            catch (EmployeeLeaveAllocationException ex)
            {
                _logger.LogError(ex, "Error updating allocation for AllocationId {AllocationId}", request.AllocationId);
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        // ===== DELETE =====
        [HttpDelete("{allocationId:int}")]
        public async Task<IActionResult> Delete(int allocationId)
        {
            try
            {
                var deleted = await _service.DeleteAllocationAsync(allocationId);
                if (deleted)
                    return Ok(new { success = true, message = "Allocation deleted successfully" });

                return NotFound(new { success = false, message = "Allocation not found" });
            }
            catch (EmployeeLeaveAllocationException ex)
            {
                _logger.LogError(ex, "Error deleting allocation {AllocationId}", allocationId);
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        // ===== BULK INSERT =====
        [HttpPost("bulk")]
        public async Task<IActionResult> BulkAllocate([FromBody] List<EmployeeLeaveAllocationRequest> requests)
        {
            if (requests == null || !requests.Any())
                return BadRequest("No leave allocations provided.");

            try
            {
                var insertedCount = await _service.BulkAllocateLeavesAsync(requests);
                return Ok(new { success = true, message = $"{insertedCount} leave allocations created successfully." });
            }
            catch (EmployeeLeaveAllocationException ex)
            {
                _logger.LogError(ex, "Bulk leave allocation failed.");
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        // ===== EXPORT TO EXCEL =====
        [HttpGet("export")]
        public async Task<IActionResult> ExportToExcel()
        {
            try
            {
                var fileBytes = await _service.ExportAllocationsToExcelAsync();
                var fileName = $"LeaveAllocations_{DateTime.Now:yyyyMMddHHmmss}.xlsx";

                _logger.LogInformation("Leave allocations exported to Excel successfully.");

                return File(fileBytes,
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting leave allocations to Excel.");
                return StatusCode(500, new { success = false, message = $"Internal server error: {ex.Message}" });
            }
        }

        // ===== IMPORT FROM EXCEL =====
        public class LeaveAllocationImportRequest
        {
            public IFormFile File { get; set; }
        }

        [HttpPost("import")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> ImportFromExcel([FromForm] LeaveAllocationImportRequest request)
        {
            if (request.File == null || request.File.Length == 0)
            {
                _logger.LogWarning("No file uploaded for leave allocation import.");
                return BadRequest(new { success = false, message = "No file uploaded." });
            }

            try
            {
                using var ms = new MemoryStream();
                await request.File.CopyToAsync(ms);
                ms.Position = 0;

                var importedAllocations = await _service.ImportAllocationsFromExcelAsync(ms);
                _logger.LogInformation("Imported {Count} leave allocations from Excel successfully.", importedAllocations.Count);

                return Ok(new
                {
                    success = true,
                    message = $"Imported {importedAllocations.Count} allocations successfully",
                    data = importedAllocations
                });
            }
            catch (EmployeeLeaveAllocationException ex)
            {
                _logger.LogError(ex, "Business error importing leave allocations from Excel.");
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error importing leave allocations from Excel.");
                return StatusCode(500, new { success = false, message = $"Internal server error: {ex.Message}" });
            }
        }
    }
}
