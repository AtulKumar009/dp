using DocumentFormat.OpenXml.Office2010.Excel;
using HIT.BLL.Interfaces.Policy.Work_Type;
using HIT.Common.DTOs.Policy.Work_Type;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkTypeMasterController : ControllerBase
    {
        private readonly IWorkTypeMasterService _service;

        public WorkTypeMasterController(IWorkTypeMasterService service)
        {
            _service = service;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] WorkTypeMasterRequest request)
        {
            var response = await _service.CreateWorkTypeAsync(request);
            return Ok(new { message = "Work Type created", data = response });
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var list = await _service.GetAllWorkTypesAsync();
            return Ok(new { message = "Fetched all Work Types", data = list });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _service.GetWorkTypeByIdAsync(id);
            if (response == null) return NotFound(new { message = "Work Type not found" });
            return Ok(new { message = "Fetched Work Type", data = response });
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] WorkTypeMasterRequest request)
        {
            var updated = await _service.UpdateWorkTypeAsync(id, request);
            if (!updated) return NotFound(new { message = "Update failed" });
            return Ok(new { message = "Work Type updated successfully" });
        }
    }
}
