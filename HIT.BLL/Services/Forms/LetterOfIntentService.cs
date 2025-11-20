using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms.LetterOfIntentDTO;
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
    public class LetterOfIntentService : ILetterOfIntentService
    {
        private readonly ILetterOfIntentRepository _letterOfIntentRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public LetterOfIntentService(
            ILetterOfIntentRepository letterOfIntentRepository,
            ITokenHelper tokenHelper,
            IHttpContextAccessor httpContextAccessor)
        {
            _letterOfIntentRepository = letterOfIntentRepository;
            _tokenHelper = tokenHelper;
            _httpContextAccessor = httpContextAccessor;
        }

        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company context missing");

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

        public async Task<List<LetterOfIntentResponseDto>> GetAllLetterOfIntent()
        {
            int companyId = GetCurrentCompanyId();
            var lois = await _letterOfIntentRepository.GetAllLetterOfIntent(companyId);

            return lois.Select(MapToDto).ToList();
        }

        public async Task<LetterOfIntentResponseDto?> GetLetterOfIntentByIdAsync(int LOIId)
        {
            int companyId = GetCurrentCompanyId();
            var loi = await _letterOfIntentRepository.GetLetterOfIntentById(LOIId, companyId);
            return loi == null ? null : MapToDto(loi);
        }

        public async Task<LetterOfIntentResponseDto> CreateLetterOfIntentAsync(LetterOfIntentRequestDto request)
        {
            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            var loi = new LetterOfIntent
            {
                CandidateName = request.CandidateName,
                FatherName = request.FatherName,
                Address = request.Address,
                Email = request.Email,
                Phone = request.Phone,
                Position = request.Position,
                Department = request.Department,
                DateOfJoining = request.DateOfJoining,
                Location = request.Location,
                Stipend = request.Stipend,
                Salary = request.Salary,
                Duration = request.Duration,
                IssueDate = DateTime.UtcNow,
                CompanyId = companyId,
                CompanyName = request.CompanyName,
                CompanyAddress = request.CompanyAddress,
                TermsAndConditions = request.TermsAndConditions,
                AuthorizedSignatory = request.AuthorizedSignatory,
                IsAccepted = false,
                AcceptedDate = null,
                CreatedBy = userId,
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = 0,
                UpdatedOn = DateTime.MinValue
            };

            int newId = await _letterOfIntentRepository.CreateLetterOfIntentAsync(loi);
            loi.LOIId = newId;

            return MapToDto(loi);
        }

        private LetterOfIntentResponseDto MapToDto(LetterOfIntent loi)
        {
            return new LetterOfIntentResponseDto
            {
                LOIId = loi.LOIId,
                CandidateName = loi.CandidateName,
                FatherName = loi.FatherName,
                Address = loi.Address,
                Email = loi.Email,
                Phone = loi.Phone,
                Position = loi.Position,
                Department = loi.Department,
                DateOfJoining = loi.DateOfJoining,
                Location = loi.Location,
                Stipend = loi.Stipend,
                Salary = loi.Salary,
                Duration = loi.Duration,
                IssueDate = loi.IssueDate,
                CompanyId = loi.CompanyId,
                CompanyName = loi.CompanyName,
                CompanyAddress = loi.CompanyAddress,
                TermsAndConditions = loi.TermsAndConditions,
                AuthorizedSignatory = loi.AuthorizedSignatory,
                IsAccepted = loi.IsAccepted,
                AcceptedDate = loi.AcceptedDate,
                CreatedBy = loi.CreatedBy,
                CreatedOn = loi.CreatedOn,
                UpdatedBy = loi.UpdatedBy,
                UpdatedOn = loi.UpdatedOn
            };
        }
    }
}
