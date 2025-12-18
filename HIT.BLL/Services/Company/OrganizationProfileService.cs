using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.Company;
using HIT.Common.DTOs.Company;
using HIT.Common.DTOs.WorkLocation;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Company;
using HIT.DAL.Models.Company;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Company
{
    public class OrganizationProfileService : IOrganizationProfileService
    {
        private readonly IOrganizationProfileRepository _repository;
        private readonly ICloudinaryService _cloudinary;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        private readonly ILogger<OrganizationProfileService> _logger;

        public OrganizationProfileService(
            IOrganizationProfileRepository repository,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper,
            ICloudinaryService cloudinary,
            ILogger<OrganizationProfileService> logger)  // <-- add this
        {
            _repository = repository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
            _cloudinary = cloudinary;
            _logger = logger;
        }


        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!companyId.HasValue) throw new UnauthorizedAccessException("Company context missing");
            return companyId.Value;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                throw new UnauthorizedAccessException("User ID not found or invalid.");
            return userId;
        }

        public async Task<OrganizationProfileResponse?> GetByCompanyAsync()
        {
            int companyId = GetCurrentCompanyId();
            var profile = await _repository.GetByCompanyIdAsync(companyId);
            if (profile == null) return null;

            return MapToResponse(profile);
        }

        public async Task<IEnumerable<OrganizationProfileResponse>> GetAllAsync()
        {
            int companyId = GetCurrentCompanyId();
            var profiles = await _repository.GetAllAsync();
            return profiles
                .Where(p => p.CompanyId == companyId)
                .Select(MapToResponse);
        }

        public async Task<int> SaveAsync(OrganizationProfileRequest request)
        {
            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            // Validate WorkLocation exists
            var workLocation = await _repository.GetWorkLocationByIdAsync(request.CompanyAddressId);
            if (workLocation == null)
            {
                throw new ArgumentException($"WorkLocation with Id {request.CompanyAddressId} does not exist.");
            }

            var existing = await _repository.GetByCompanyIdAsync(companyId);

            var profile = existing ?? new OrganizationProfile
            {
                CompanyId = companyId,
                CreatedAt = DateTime.UtcNow
            };

            profile.CompanyAddressId = request.CompanyAddressId;
            profile.BusinessCountry = request.BusinessCountry;
            profile.Industry = request.Industry;
            profile.CompanyEmail = request.CompanyEmail;

            // Upload images if present
            if (request.OrgLogo != null)
                profile.OrgLogo = await _cloudinary.UploadImageAsync(request.OrgLogo.OpenReadStream(), request.OrgLogo.FileName);

            if (request.OrgHeaderImage != null)
                profile.OrgHeaderImage = await
_cloudinary.UploadImageAsync(request.OrgHeaderImage.OpenReadStream(
), request.OrgHeaderImage.FileName);

            if (request.OrgFooterImage != null)
                profile.OrgFooterImage = await _cloudinary.UploadImageAsync(request.OrgFooterImage.OpenReadStream(), request.OrgFooterImage.FileName);

            if (request.OrgSignature != null)
                profile.OrgSignature = await _cloudinary.UploadImageAsync(request.OrgSignature.OpenReadStream(), request.OrgSignature.FileName);

            if (existing == null)
            {
                var newId = await _repository.CreateAsync(profile);
                return newId;
            }
            else
            {
                profile.OrganizationProfileId = existing.OrganizationProfileId;
                await _repository.UpdateFullAsync(profile);
                return existing.OrganizationProfileId;
            }
        }



        public async Task<bool> UpdatePartialAsync(int id, OrganizationProfileUpdateRequest request)
        {
            int companyId = GetCurrentCompanyId();

            var profile = await _repository.GetByCompanyIdAsync(companyId);
            if (profile == null || profile.OrganizationProfileId != id)
                return false;

            var fields = new Dictionary<string, object>();

            if (request.CompanyAddressId.HasValue)
            {
                // Validate WorkLocation exists
                var workLocation = await _repository.GetWorkLocationByIdAsync(request.CompanyAddressId.Value);
                if (workLocation == null)
                    throw new ArgumentException($"WorkLocation with Id {request.CompanyAddressId.Value} does not exist.");

                fields.Add("CompanyAddressId", request.CompanyAddressId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.BusinessCountry))
                fields.Add("BusinessCountry", request.BusinessCountry);

            if (!string.IsNullOrWhiteSpace(request.Industry))
                fields.Add("Industry", request.Industry);

            if (!string.IsNullOrWhiteSpace(request.CompanyEmail))
                fields.Add("CompanyEmail", request.CompanyEmail);

            // Image handling (upload only if changed)
            if (request.OrgLogo != null)
                fields.Add("OrgLogo", await _cloudinary.UploadImageAsync(request.OrgLogo.OpenReadStream(), request.OrgLogo.FileName));

            if (request.OrgHeaderImage != null)
                fields.Add("OrgHeaderImage", await _cloudinary.UploadImageAsync(request.OrgHeaderImage.OpenReadStream(), request.OrgHeaderImage.FileName));

            if (request.OrgFooterImage != null)
                fields.Add("OrgFooterImage", await _cloudinary.UploadImageAsync(request.OrgFooterImage.OpenReadStream(), request.OrgFooterImage.FileName));

            if (request.OrgSignature != null)
                fields.Add("OrgSignature", await _cloudinary.UploadImageAsync(request.OrgSignature.OpenReadStream(), request.OrgSignature.FileName));

            return await _repository.UpdatePartialAsync(id, companyId, fields);
        }

        public async Task<OrganizationProfileFullResponse?> GetFullAsync()
        {
            int companyId = GetCurrentCompanyId();
            var profile = await _repository.GetByCompanyIdAsync(companyId);
            if (profile == null) return null;

            return new OrganizationProfileFullResponse
            {
                OrganizationProfileId = profile.OrganizationProfileId,
                OrgLogo = profile.OrgLogo,
                OrgHeaderImage = profile.OrgHeaderImage,
                OrgFooterImage = profile.OrgFooterImage,
                OrgSignature = profile.OrgSignature,
                CompanyEmail = profile.CompanyEmail,
                CompanyId = profile.CompanyId,
                CompanyAddressId = profile.CompanyAddressId,

                Company = new CompanyMasterResponse
                {
                    CompanyId = profile.Company.CompanyId,
                    CompanyName = profile.Company.CompanyName,
                    CompanyCode = profile.Company.CompanyCode,
                    CreatedBy = profile.Company.CreatedBy,
                    CreatedAt = profile.Company.CreatedAt
                },

                WorkLocation = new WorkLocationResponse
                {
                    Id = profile.WorkLocation.Id,
                    Name = profile.WorkLocation.Name,
                    AddressLine1 = profile.WorkLocation.AddressLine1,
                    AddressLine2 = profile.WorkLocation.AddressLine2,
                    City = profile.WorkLocation.City,
                    State = profile.WorkLocation.State,
                    PinCode = profile.WorkLocation.PinCode,
                    CompanyId = profile.WorkLocation.CompanyId
                }
            };
        }


        private OrganizationProfileResponse MapToResponse(OrganizationProfile profile)
        {
            return new OrganizationProfileResponse
            {
                OrganizationProfileId = profile.OrganizationProfileId,
                CompanyId = profile.CompanyId,
                CompanyAddressId = profile.CompanyAddressId,
                OrgLogo = profile.OrgLogo,
                OrgHeaderImage = profile.OrgHeaderImage,
                OrgFooterImage = profile.OrgFooterImage,
                OrgSignature = profile.OrgSignature,
                BusinessCountry = profile.BusinessCountry,
                Industry = profile.Industry,
                CompanyEmail = profile.CompanyEmail,
                CompanyName = profile.Company?.CompanyName ?? string.Empty,
                WorkLocationName = profile.WorkLocation?.Name ?? string.Empty,
                WorkLocationAddress = profile.WorkLocation != null
                    ? $"{profile.WorkLocation.AddressLine1}, {profile.WorkLocation.AddressLine2}, {profile.WorkLocation.City}, {profile.WorkLocation.State}, {profile.WorkLocation.PinCode}"
                    : string.Empty,
                CreatedAt = profile.CreatedAt
            };
        }
    }
}
