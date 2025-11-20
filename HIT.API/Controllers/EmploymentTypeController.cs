using HIT.BLL.Interfaces.Policy.Work_Type;
using HIT.Common.DTOs.Policy.Work_Type;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers
{


    [ApiController]
    [Route("api/[controller]")]
    public class EmploymentTypeController : ControllerBase
    {
        private readonly IEmploymentTypeMasterService _service;

        public EmploymentTypeController(IEmploymentTypeMasterService service)
        {
            _service = service;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] EmploymentTypeMasterRequest dto)
        {
            var response = await _service.CreateEmploymentTypeAsync(dto);
            return Ok(new { message = "Employment type added", data = response });
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var list = await _service.GetAllEmploymentTypesAsync();
            return Ok(new { message = "Fetched all employment types", data = list });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _service.GetEmploymentTypeByIdAsync(id);
            if (response == null) return NotFound(new { message = "Employment type not found" });
            return Ok(new { message = "Fetched employment type", data = response });
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] EmploymentTypeMasterRequest dto)
        {
            var updated = await _service.UpdateEmploymentTypeAsync(id, dto);
            if (!updated) return NotFound(new { message = "Update failed" });
            return Ok(new { message = "Employment type updated successfully" });
        }
    }
}
