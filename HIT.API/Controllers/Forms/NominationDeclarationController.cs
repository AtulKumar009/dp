using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms.NominationDeclarationDTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace HIT.API.Controllers.Forms
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // protect endpoints with JWT
    public class NominationDeclarationController : ControllerBase
    {
        private readonly INominationDeclarationService _nominationDeclarationService;

        public NominationDeclarationController(INominationDeclarationService nominationDeclarationService)
        {
            _nominationDeclarationService = nominationDeclarationService;
        }

        /// <summary>
        /// Create a new nomination declaration
        /// </summary>
        [HttpPost("create")]
        public async Task<IActionResult> CreateNominationDeclaration([FromBody] NominationDeclarationRequestDTO request)
        {
            try
            {
                if (request == null)
                    return BadRequest("Request cannot be null.");

                var id = await _nominationDeclarationService.CreateNominationDeclarationAsync(request);
                return Ok(new { DeclarationId = id, Message = "Nomination Declaration created successfully." });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = $"Failed to create nomination declaration: {ex.Message}" });
            }
        }

        /// <summary>
        /// Get nomination declaration by Id
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetNominationDeclarationById(int id, [FromQuery] int companyId)
        {
            try
            {
                var data = await _nominationDeclarationService.GetNominationDeclarationByIdAsync(id);
                if (data == null)
                    return NotFound(new { Message = "Nomination Declaration not found." });

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = $"Failed to fetch nomination declaration: {ex.Message}" });
            }
        }


        [HttpGet("all")]
        public async Task<IActionResult> GetAllNominationDeclarations()
        {
            try
            {
                var list = await _nominationDeclarationService.GetAllNominationDeclarationsAsync();
                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = $"Failed to fetch nomination declarations: {ex.Message}" });
            }
        }
    }
}
