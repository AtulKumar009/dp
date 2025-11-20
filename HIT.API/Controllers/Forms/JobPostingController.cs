using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms.JobPostingDTO;
using Microsoft.AspNetCore.Mvc;
using System;

namespace HIT.API.Controllers.Forms
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobPostingController : ControllerBase
    {
        private readonly IJobPostingService _jobPostingService;

        public JobPostingController(IJobPostingService jobPostingService)
        {
            _jobPostingService = jobPostingService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateJobPosting([FromBody] JobPostingRequestDto request)
        {
            if (request == null)
            {
                Console.WriteLine("[DEBUG] CreateJobPosting: Request body is null.");
                return BadRequest(new { message = "Job posting data is required." });
            }

            try
            {
                var jobId = await _jobPostingService.CreateJobPostingAsync(request);

                return Ok(new
                {
                    status = 201,
                    message = "Job posting created successfully",
                    data = new { JobId = jobId }
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] CreateJobPosting failed:");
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
                    message = "Something went wrong. Please try again later.",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetJobPostingById(int id)
        {
            try
            {
                var result = await _jobPostingService.GetJobPostingByIdAsync(id);

                if (result == null)
                    return NotFound(new { message = $"Job posting with ID {id} not found." });

                return Ok(new
                {
                    status = 200,
                    message = "Job posting fetched successfully",
                    data = result
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetJobPostingById failed:");
                Console.WriteLine(ex.Message);

                return StatusCode(500, new
                {
                    message = "Error fetching job posting.",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllJobPostings()
        {
            try
            {
                var result = await _jobPostingService.GetAllJobPostingsToApplyAsync();

                if (result == null || !result.Any())
                    return NotFound(new { message = "No job postings found." });

                return Ok(new
                {
                    status = 200,
                    message = "Job postings fetched successfully",
                    data = result
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetAllJobPostings failed:");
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
                    message = "Error fetching job postings.",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }
        
    }
}
