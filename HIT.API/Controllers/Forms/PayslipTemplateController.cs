using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace HIT.API.Controllers.Forms
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PayslipTemplateController : ControllerBase
    {
        private readonly IPayslipTemplateService _service;

        public PayslipTemplateController(IPayslipTemplateService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PayslipTemplateRequest request)
        {
            var id = await _service.CreateAsync(request);
            return Ok(new { TemplateId = id });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _service.GetAllAsync();
            return Ok(data);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPut("{id:int}/set-default")]
        public async Task<IActionResult> SetDefault(int id)
        {
            await _service.SetDefaultAsync(id);
            return Ok(new { message = "Default template updated successfully" });
        }

        [HttpPut("{id:int}/config")]
        public async Task<IActionResult> UpdateConfig(
    int id,
    [FromBody] PayslipTemplateConfigRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.ConfigJson))
                return BadRequest("ConfigJson is required");

            await _service.UpdateConfigAsync(id, request.ConfigJson);

            return Ok(new { message = "Template configuration saved successfully" });
        }

    }
}