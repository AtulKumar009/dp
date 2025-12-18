using HIT.BLL.Exceptions;
using HIT.BLL.Interfaces.Leave_Policy;
using HIT.Common.DTOs.Leave_Policy;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace HIT.API.Controllers.Leave_Policy
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeLeavePolicyAllocationController : ControllerBase
    {
        private readonly IEmployeeLeavePolicyAllocationService _service;

        public EmployeeLeavePolicyAllocationController(IEmployeeLeavePolicyAllocationService service)
        {
            _service = service;
        }

        // ============================
        // CREATE ALLOCATION
        // ============================
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EmployeeLeavePolicyAllocationRequest request)
        {
            try
            {
                var result = await _service.CreateAsync(request);
                return Ok(new { Success = true, Data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        // ============================
        // GET ALLOCATION BY ID
        // ============================
        [HttpGet("{allocationId}")]
        public async Task<IActionResult> GetById(int allocationId)
        {
            try
            {
                var result = await _service.GetByIdAsync(allocationId);
                if (result == null)
                    return NotFound(new { Success = false, Message = "Allocation not found" });

                return Ok(new { Success = true, Data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        // ============================
        // GET ALL ALLOCATIONS FOR EMPLOYEE
        // ============================
        [HttpGet("employee/{employeeId}")]
        public async Task<IActionResult> GetByEmployee(int employeeId)
        {
            try
            {
                var result = await _service.GetByEmployeeAsync(employeeId);
                return Ok(new { Success = true, Data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        // ============================
        // UPDATE ALLOCATION
        // ============================
        [HttpPut("{allocationId}")]
        public async Task<IActionResult> Update(int allocationId, [FromBody] EmployeeLeavePolicyAllocationRequest request)
        {
            try
            {
                var result = await _service.UpdateAsync(allocationId, request);
                if (result == null)
                    return NotFound(new { Success = false, Message = "Allocation not found" });

                return Ok(new { Success = true, Data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        // ============================
        // DELETE (DEACTIVATE) ALLOCATION
        // ============================
        [HttpDelete("{allocationId}")]
        public async Task<IActionResult> Delete(int allocationId)
        {
            try
            {
                var success = await _service.DeleteAsync(allocationId);
                if (!success)
                    return NotFound(new { Success = false, Message = "Allocation not found or already inactive" });

                return Ok(new { Success = true, Message = "Allocation deactivated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        // ============================
        // GET ALL ALLOCATIONS
        // ============================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _service.GetAllAsync();
                return Ok(new { Success = true, Data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        // ============================
        // EXPORT TO EXCEL
        [HttpGet("export")]
        public async Task<IActionResult> Export()
        {
            try
            {
                var fileBytes = await _service.ExportToExcelAsync();
                return File(fileBytes,
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            "EmployeeLeavePolicyAllocations.xlsx");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        public class EmployeeLeavePolicyImportRequest
        {
            [Required]
            public IFormFile File { get; set; }
        }
        // ============================
        // IMPORT FROM EXCEL
        // ============================
        [HttpPost("import-Leave")]
        public async Task<IActionResult> Import([FromForm] EmployeeLeavePolicyImportRequest request)
        {
            try
            {
                if (request.File == null || request.File.Length == 0)
                    return BadRequest(new { Success = false, Message = "No file uploaded." });

                using var stream = request.File.OpenReadStream();
                var result = await _service.ImportFromExcelAsync(stream);

                return Ok(new { Success = true, Data = result });
            }
            catch (ModuleSoftwareException ex) // exact row errors captured here
            {
                return BadRequest(new { Success = false, Message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = "An unexpected error occurred.", Details = ex.Message });
            }
        }

    }
}
