using HIT.BLL.Interfaces.Policy.Work_Type;
using HIT.Common.DTOs.Policy.Work_Type;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkNatureMasterController : ControllerBase
    {
        private readonly IWorkNatureMasterService _service;

        public WorkNatureMasterController(IWorkNatureMasterService service)
        {
            _service = service;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateWorkNature([FromBody] WorkNatureMasterRequest dto)
        {
            if (dto == null) return BadRequest("Request body is null.");
            var response = await _service.CreateWorkNatureAsync(dto);
            return Ok(new { message = "Work Nature created successfully", data = response });
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllWorkNatures()
        {
            var response = await _service.GetAllWorkNaturesAsync();
            return Ok(new { message = "Work Natures fetched successfully", data = response });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetWorkNatureById(int id)
        {
            var response = await _service.GetWorkNatureByIdAsync(id);
            if (response == null) return NotFound(new { message = "Work Nature not found" });
            return Ok(new { message = "Work Nature fetched successfully", data = response });
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateWorkNature(int id, [FromBody] WorkNatureMasterRequest dto)
        {
            if (dto == null) return BadRequest("Request body is null.");
            var updated = await _service.UpdateWorkNatureAsync(id, dto);
            if (!updated) return NotFound(new { message = "Work Nature not found or update failed" });
            return Ok(new { message = "Work Nature updated successfully" });
        }
    }
}
