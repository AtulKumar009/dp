using HIT.BLL.Interfaces.Company;
using HIT.Common.DTOs.Company;
using HIT.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HIT.API.Controllers.Company
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyService _companyService;

        public CompanyController(ICompanyService companyService)
        {
            _companyService = companyService;
        }

        // POST: api/Company/create
        [HttpPost("create")]
        public async Task<IActionResult> CreateCompanyAsync([FromBody] CompanyMasterRequest model)
        {
            try
            {
                if (model == null)
                    return BadRequest("Company data is required.");

                // Map user from claims
                var currentUser = new User
                {
                    UserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0"),
                    Name = User.Identity?.Name ?? "System",
                    EmailOrPhone = User.FindFirst(ClaimTypes.Email)?.Value ?? "",
                    Role = User.FindFirst(ClaimTypes.Role)?.Value ?? "User",
                    CompanyId = 0, // initially 0, will be updated after company creation
                    Latitude = double.TryParse(User.FindFirst("Latitude")?.Value, out var lat) ? lat : 0,
                    Longitude = double.TryParse(User.FindFirst("Longitude")?.Value, out var lng) ? lng : 0
                };

                // Call service
                var (company, newToken) = await _companyService.CreateCompanyAsync(model, currentUser);

                // Return company + updated token
                return Created($"/api/Company/{company.CompanyId}", new
                {
                    Company = company,
                    Token = newToken
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error creating company",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }
        // GET: api/Company
        [HttpGet]
        public async Task<IActionResult> GetAllCompaniesAsync()
        {
            try
            {
                var companies = await _companyService.GetAllCompaniesAsync();
                return Ok(companies);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error retrieving companies",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

        // GET: api/Company/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetCompanyByIdAsync(int id)
        {
            try
            {
                var company = await _companyService.GetCompanyByIdAsync(id);
                if (company == null)
                    return NotFound(new { message = $"Company with ID {id} not found." });

                return Ok(company);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = $"Error retrieving company with ID {id}",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }
    }
}
