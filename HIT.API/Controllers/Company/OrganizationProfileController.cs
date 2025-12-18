using HIT.BLL.Interfaces.Company;
using HIT.Common.DTOs.Company;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers.Company
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrganizationProfileController : ControllerBase
    {
        private readonly IOrganizationProfileService _service;
        private readonly ILogger<OrganizationProfileController> _logger;

        public OrganizationProfileController(
            IOrganizationProfileService service,
            ILogger<OrganizationProfileController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // ---------------------------------------------------------
        // GET BASIC PROFILE
        // ---------------------------------------------------------
        [HttpGet]
        public async Task<ActionResult<OrganizationProfileResponse>> Get()
        {
            try
            {
                var profile = await _service.GetByCompanyAsync();
                if (profile == null)
                    return NotFound("Organization profile not found for the current company.");

                return Ok(profile);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching OrganizationProfile");
                return StatusCode(500, "Internal server error");
            }
        }

        // ---------------------------------------------------------
        // GET ALL FOR CURRENT COMPANY
        // ---------------------------------------------------------
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<OrganizationProfileResponse>>> GetAll()
        {
            try
            {
                var profiles = await _service.GetAllAsync();
                return Ok(profiles);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all OrganizationProfile records");
                return StatusCode(500, "Internal server error");
            }
        }

        // ---------------------------------------------------------
        // CREATE OR UPDATE (FULL SAVE)
        // ---------------------------------------------------------
        [HttpPost]
        public async Task<ActionResult<int>> Save([FromForm] OrganizationProfileRequest request)
        {
            if (request == null)
            {
                _logger.LogWarning("OrganizationProfileRequest is NULL");
                return BadRequest("Request cannot be null");
            }

            // Logging incoming data
            _logger.LogInformation("Saving OrganizationProfile...");
            _logger.LogInformation("CompanyAddressId: {CompanyAddressId}", request.CompanyAddressId);
            _logger.LogInformation("BusinessCountry: {BusinessCountry}", request.BusinessCountry);
            _logger.LogInformation("Industry: {Industry}", request.Industry);
            _logger.LogInformation("CompanyEmail: {CompanyEmail}", request.CompanyEmail);
            _logger.LogInformation("OrgLogo: {OrgLogo}", request?.OrgLogo?.FileName ?? "null");
            _logger.LogInformation("Header: {OrgHeaderImage}", request?.OrgHeaderImage?.FileName ?? "null");
            _logger.LogInformation("Footer: {OrgFooterImage}", request?.OrgFooterImage?.FileName ?? "null");
            _logger.LogInformation("Signature: {OrgSignature}", request?.OrgSignature?.FileName ?? "null");

            try
            {
                var id = await _service.SaveAsync(request);
                return Ok(new { OrganizationProfileId = id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving OrganizationProfile");
                return StatusCode(500, "Internal server error");
            }
        }

        // ---------------------------------------------------------
        // PARTIAL UPDATE (PATCH)
        // ---------------------------------------------------------
        [HttpPatch("update/{id}")]
        public async Task<IActionResult> UpdatePartial(int id, [FromForm] OrganizationProfileUpdateRequest request)
        {
            try
            {
                var updated = await _service.UpdatePartialAsync(id, request);

                return updated
                    ? Ok(new { message = "Updated successfully" })
                    : BadRequest("Update failed");
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in partial update");
                return StatusCode(500, "Internal server error");
            }
        }

        // ---------------------------------------------------------
        // GET FULL PROFILE WITH RELATIONS
        // ---------------------------------------------------------
        [HttpGet("full")]
        public async Task<ActionResult<OrganizationProfileFullResponse>> GetFull()
        {
            try
            {
                var profile = await _service.GetFullAsync();
                if (profile == null)
                    return NotFound("Full organization profile not found.");

                return Ok(profile);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching full OrganizationProfile");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
