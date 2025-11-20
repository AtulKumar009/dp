using HIT.BLL.DTOs.Forms;
using HIT.BLL.Interfaces.Forms;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.API.Controllers.Forms
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Requires JWT authentication
    public class ConfirmationLetterController : ControllerBase
    {
        private readonly IConfirmationLetterService _confirmationLetterService;

        public ConfirmationLetterController(IConfirmationLetterService confirmationLetterService)
        {
            _confirmationLetterService = confirmationLetterService;
        }

        // 🔹 Create a new confirmation letter
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ConfirmationLetterRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _confirmationLetterService.CreateConfirmationLetterAsync(request);

            return Ok(new { ConfirmationId = response.ConfirmationId });
        }

        // 🔹 Get confirmation letter by ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var letter = await _confirmationLetterService.GetConfirmationLetterByIdAsync(id);
            if (letter == null)
                return NotFound();

            return Ok(letter);
        }

        // 🔹 Get all confirmation letters for current company
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var letters = await _confirmationLetterService.GetAllConfirmationLettersAsync();
            return Ok(letters);
        }
    }
}
