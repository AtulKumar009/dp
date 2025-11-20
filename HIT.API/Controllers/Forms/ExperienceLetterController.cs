using DocumentFormat.OpenXml.Bibliography;
using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms.ExperienceLetterDTO;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers.Forms
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExperienceLetterController : ControllerBase
    {
        private readonly IExperienceLetterService _experienceLetterservice;

        public ExperienceLetterController(IExperienceLetterService experienceLetterservice)
        {
            _experienceLetterservice = experienceLetterservice;
        }
        [HttpPost]
        public async Task<IActionResult> CreateExperienceLetter([FromForm] ExperienceLetterRequestDto request, IFormFile signatureFile)
        {
            if (request == null)
                return BadRequest(new { message = "Experience data is required." });

            try
            {
                var response = await _experienceLetterservice.CreateExperienceLetterAsync(request, signatureFile);

                return Ok(new
                {
                    status = 201,
                    message = "Experience letter created successfully",
                    data = response
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] CreateExperienceLetter failed: " + ex.Message);
                return StatusCode(500, new { message = "Something went wrong.", error = ex.Message });
            }
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetExperienceLetterById(int ExperienceLetterId)
        {
            try
            {
                var result = await _experienceLetterservice.GetExperienceLetterByIdAsync( ExperienceLetterId);
                if (result == null)
                    return NotFound(new { message = $"Experience record with Id{ExperienceLetterId}not found." });
                return Ok(new
                {
                    status = 200,
                    message = "ExperienceLetter record fetched successfully",
                    data = result
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetExperienceLetterById failed:");
                Console.WriteLine(ex.Message);

                return StatusCode(500, new
                {
                    message = "Error fetching ExperienceLetter record.",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }

        }
        [HttpGet]
        public async Task<IActionResult> GetAllExperienceLetter()
        {
            try
            {
                var result = await _experienceLetterservice.GetAllExperienceLetterAsync();
                if (result == null)
                    return NotFound(new { message = "No ExperienceLetter records found." });
                return Ok(new
                {
                    status = 200,
                    message = "ExperienceLetter records fetched successfully",
                    data = result
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetAllExperienceLetter failed:");
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);

                if (ex.InnerException != null)
                {
                    Console.WriteLine("[INNER EXCEPTION]");
                    Console.WriteLine(ex.InnerException.Message);
                    Console.WriteLine(ex.InnerException.StackTrace);
                }

                return StatusCode(500, new
                {
                    message = "Error fetching OnDuty records.",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }
                                  
    }
}
