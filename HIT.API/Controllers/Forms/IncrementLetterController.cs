using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms.IncrementLetterDTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.API.Controllers.Forms
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Ensure only authenticated users can access
    public class IncrementLetterController : ControllerBase
    {
        private readonly IIncrementLetterService _incrementLetterService;

        public IncrementLetterController(IIncrementLetterService incrementLetterService)
        {
            _incrementLetterService = incrementLetterService;
        }

        // POST: api/IncrementLetter
        [HttpPost]
        public async Task<IActionResult> CreateIncrementLetter([FromBody] IncrementLetterRequestDTO request)
        {
            if (request == null)
                return BadRequest("Request cannot be null.");

            try
            {
                var result = await _incrementLetterService.CreateIncrementLetterAsync(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] IncrementLetterController.CreateIncrementLetter: " + ex.Message);
                return StatusCode(500, "Failed to create increment letter.");
            }
        }

        // GET: api/IncrementLetter/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetIncrementLetterById(int id)
        {
            try
            {
                var result = await _incrementLetterService.GetIncrementLetterByIdAsync(id);
                if (result == null)
                    return NotFound("Increment letter not found.");

                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] IncrementLetterController.GetIncrementLetterById: " + ex.Message);
                return StatusCode(500, "Failed to fetch increment letter.");
            }
        }

        // GET: api/IncrementLetter
        [HttpGet]
        public async Task<IActionResult> GetAllIncrementLetters()
        {
            try
            {
                var result = await _incrementLetterService.GetAllIncrementLettersAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] IncrementLetterController.GetAllIncrementLetters: " + ex.Message);
                return StatusCode(500, "Failed to fetch increment letters.");
            }
        }
    }
}
