using HIT.BLL.Interfaces.Forms;
using HIT.BLL.Services.Forms;
using HIT.Common.DTOs.Forms;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.API.Controllers.Forms
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]  // Uncomment to secure your endpoints
    public class AppointmentLetterController : ControllerBase
    {
        private readonly IAppointmentLetterService _appointmentLetterService;
        private readonly ILogger<AppointmentLetterService> _logger;

        public AppointmentLetterController(
            
            IAppointmentLetterService appointmentLetterService,
            ILogger<AppointmentLetterService> logger
            
            )
        {
            _appointmentLetterService = appointmentLetterService;
            _logger = logger;
        }

        /// <summary>
        /// Get all appointment letters for current company
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<AppointmentLetterResponseDto>>> GetAll()
        {
            try
            {
                var letters = await _appointmentLetterService.GetAllAppointmentLettersAsync();
                return Ok(letters);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to fetch appointment letters", error = ex.Message });
            }
        }

        /// <summary>
        /// Get appointment letter by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<AppointmentLetterResponseDto>> GetById(int id)
        {
            try
            {
                var letter = await _appointmentLetterService.GetAppointmentLetterByIdAsync(id);
                if (letter == null)
                    return NotFound(new { message = $"Appointment letter with Id {id} not found" });

                return Ok(letter);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to fetch appointment letter", error = ex.Message });
            }
        }

        /// <summary>
        /// Create a new appointment letter with digital signature upload
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<AppointmentLetterResponseDto>> Create(
      [FromForm] AppointmentLetterRequestDto request,
      IFormFile signatureFile,
      IFormFile? companyLogoFile)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var newLetter = await _appointmentLetterService.CreateAppointmentLetterAsync(
                    request, signatureFile, companyLogoFile);

                return CreatedAtAction(nameof(GetById), new { id = newLetter.AppointmentId }, newLetter);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Validation error in create appointment letter.");
                return BadRequest(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogError(ex, "Unauthorized in create appointment letter");
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled error in create appointment letter");
                return StatusCode(500, new { message = "Failed to create appointment letter", error = ex.Message });
            }
        }
    }
}
