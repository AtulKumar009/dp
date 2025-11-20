using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms.OfferLetterDTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.API.Controllers.Forms
{
    [Route("api/[controller]")]
    [ApiController]
    public class OfferLetterController : ControllerBase
    {
        private readonly IOfferLetterService _offerLetterService;

        public OfferLetterController(IOfferLetterService offerLetterService)
        {
            _offerLetterService = offerLetterService;
        }

        // POST: api/OfferLetter
        [HttpPost]
        //[Authorize] // Only authenticated users
        public async Task<ActionResult<OfferLetterResponseDto>> CreateOfferLetter([FromBody] OfferLetterRequestDto request)
        {
            try
            {
                if (request == null)
                    return BadRequest("Offer letter request cannot be null.");

                var result = await _offerLetterService.CreateOfferLetterAsync(request);
                return CreatedAtAction(nameof(GetOfferLetterById), new { offerId = result.OfferId }, result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] CreateOfferLetter failed: " + ex.Message);
                return StatusCode(500, "Internal server error.");
            }
        }

        // GET: api/OfferLetter/{offerId}
        [HttpGet("{offerId:int}")]
       // [Authorize]
        public async Task<ActionResult<OfferLetterResponseDto>> GetOfferLetterById(int offerId)
        {
            try
            {
                var offerLetter = await _offerLetterService.GetOfferLetterByIdAsync(offerId);

                if (offerLetter == null)
                    return NotFound($"Offer letter with ID {offerId} not found.");

                return Ok(offerLetter);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetOfferLetterById failed: " + ex.Message);
                return StatusCode(500, "Internal server error.");
            }
        }

        // GET: api/OfferLetter
        [HttpGet]
       // [Authorize]
        public async Task<ActionResult<List<OfferLetterResponseDto>>> GetAllOfferLetters()
        {
            try
            {
                var offerLetters = await _offerLetterService.GetAllOfferLettersAsync();
                return Ok(offerLetters);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetAllOfferLetters failed: " + ex.Message);
                return StatusCode(500, "Internal server error.");
            }
        }
    }
}
