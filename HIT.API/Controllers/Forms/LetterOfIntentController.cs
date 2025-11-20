using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms.LetterOfIntentDTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.API.Controllers.Forms
{
    [Route("api/[controller]")]
    [ApiController]
  
    public class LetterOfIntentController : ControllerBase
    {
        private readonly ILetterOfIntentService _letterOfIntentService;

        public LetterOfIntentController(ILetterOfIntentService letterOfIntentService)
        {
            _letterOfIntentService = letterOfIntentService;
        }

       
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LetterOfIntentResponseDto>>> GetAll()
        {
            try
            {
                var lois = await _letterOfIntentService.GetAllLetterOfIntent();
                return Ok(lois);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to retrieve Letters of Intent", error = ex.Message });
            }
        }

         
        [HttpGet("{id:int}")]
        public async Task<ActionResult<LetterOfIntentResponseDto>> GetById(int id)
        {
            try
            {
                var loi = await _letterOfIntentService.GetLetterOfIntentByIdAsync(id);
                if (loi == null)
                    return NotFound(new { message = $"Letter of Intent with ID {id} not found" });

                return Ok(loi);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to retrieve Letter of Intent", error = ex.Message });
            }
        }

        
        [HttpPost]
        public async Task<ActionResult<LetterOfIntentResponseDto>> Create([FromBody] LetterOfIntentRequestDto request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var loi = await _letterOfIntentService.CreateLetterOfIntentAsync(request);

                return CreatedAtAction(nameof(GetById), new { id = loi.LOIId }, loi);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to create Letter of Intent", error = ex.Message });
            }
        }
    }
}
