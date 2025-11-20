using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms.OfferLetterDTO;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Forms;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Forms
{
    public class OfferLetterService : IOfferLetterService
    {
        private readonly IOfferLetterRepository _repo;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public OfferLetterService(
            IOfferLetterRepository repo,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper)
        {
            _repo = repo;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
        }

        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!companyId.HasValue) throw new UnauthorizedAccessException("Company context missing.");
            return companyId.Value;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                throw new UnauthorizedAccessException("User ID not found in token or invalid.");

            return userId;
        }

        public async Task<OfferLetterResponseDto> CreateOfferLetterAsync(OfferLetterRequestDto request)
        {
            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            var offerLetter = new OfferLetter
            {
                CandidateName = request.CandidateName,
                CompanyId = companyId,
                Address = request.Address,
                DateOfJoining = request.DateOfJoining,
                IssuedDate = request.IssuedDate,
                JobTitle = request.JobTitle,
                EmploymentType = request.EmploymentType,
                Salary = request.Salary,
                Duration = request.Duration,
                Department = request.Department,
                TemplateId = request.TemplateId,
                CustomFieldsJson = request.CustomFieldsJson,

                CreatedBy = userId,
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = 0,
                UpdatedOn = DateTime.MinValue
            };

            var created = await _repo.CreateOfferLetterAsync(offerLetter);

            return MapToDto(created);
        }

        public async Task<OfferLetterResponseDto> GetOfferLetterByIdAsync(int offerId)
        {
            int companyId = GetCurrentCompanyId();
            var data = await _repo.GetOfferLetterById(offerId, companyId);
            if (data == null) return null;

            return MapToDto(data);
        }

        public async Task<List<OfferLetterResponseDto>> GetAllOfferLettersAsync()
        {
            int companyId = GetCurrentCompanyId();
            var list = await _repo.GetAllOfferLetterAsync(companyId);
            return list.Select(MapToDto).ToList();
        }

        private OfferLetterResponseDto MapToDto(OfferLetter data)
        {
            return new OfferLetterResponseDto
            {
                OfferId = data.OfferId,
                CandidateName = data.CandidateName,
                CompanyId = data.CompanyId,
                Address = data.Address,
                DateOfJoining = data.DateOfJoining,
                IssuedDate = data.IssuedDate,
                JobTitle = data.JobTitle,
                EmploymentType = data.EmploymentType,
                Salary = data.Salary,
                Duration = data.Duration,
                Department = data.Department,
                TemplateId = data.TemplateId,
                CustomFieldsJson = data.CustomFieldsJson,
                CreatedBy = data.CreatedBy,
                CreatedOn = data.CreatedOn,
                UpdatedBy = data.UpdatedBy,
                UpdatedOn = data.UpdatedOn
            };
        }
    }
}
