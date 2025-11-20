using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms.IncrementLetterDTO;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.Forms.IncrementLetterModel;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Forms
{
    public class IncrementLetterService : IIncrementLetterService
    {
        private readonly IIncrementLetterRepository _incrementLetterRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public IncrementLetterService(
            IIncrementLetterRepository incrementLetterRepository,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper
        )
        {
            _incrementLetterRepository = incrementLetterRepository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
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

        // ✅ Create Increment Letter
        public async Task<IncrementLetterResponseDTO> CreateIncrementLetterAsync(IncrementLetterRequestDTO request)
        {
            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            var incrementLetter = new IncrementLetter
            {
                EmployeeId = request.EmployeeId,
                FullName = request.FullName,
                Designation = request.Designation,
                Department = request.Department,
                DateOfJoining = request.DateOfJoining,
                CurrentSalary = request.CurrentSalary,
                IncrementAmount = request.IncrementAmount,
                NewSalary = request.CurrentSalary + request.IncrementAmount,
                EffectiveFrom = request.EffectiveFrom,
                Reason = request.Reason,
                IssueDate = request.IssueDate,
                TermsAndConditions = request.TermsAndConditions,
                CreatedBy = userId,
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = 0,
                UpdatedOn = DateTime.MinValue,
                companyId = companyId
            };

            incrementLetter.IncrementId = await _incrementLetterRepository.CreateIncrementLetterAsync(incrementLetter);

            return MapToResponse(incrementLetter);
        }

        // ✅ Get by Id
        public async Task<IncrementLetterResponseDTO?> GetIncrementLetterByIdAsync(int incrementId)
        {
            int companyId = GetCurrentCompanyId();
            var letter = await _incrementLetterRepository.GetIncrementLetterById(incrementId, companyId);

            return letter == null ? null : MapToResponse(letter);
        }

        // ✅ Get All
        public async Task<List<IncrementLetterResponseDTO>> GetAllIncrementLettersAsync()
        {
            int companyId = GetCurrentCompanyId();
            var letters = await _incrementLetterRepository.GetAllIncrementLetters(companyId);

            return letters.Select(MapToResponse).ToList();
        }

        // 🔹 Mapper: Entity -> DTO
        private IncrementLetterResponseDTO MapToResponse(IncrementLetter entity)
        {
            return new IncrementLetterResponseDTO
            {
                IncrementId = entity.IncrementId,
                EmployeeId = entity.EmployeeId,
                FullName = entity.FullName,
                Designation = entity.Designation,
                Department = entity.Department,
                DateOfJoining = entity.DateOfJoining,
                CurrentSalary = entity.CurrentSalary,
                IncrementAmount = entity.IncrementAmount,
                NewSalary = entity.NewSalary,
                EffectiveFrom = entity.EffectiveFrom,
                Reason = entity.Reason,
                IssueDate = entity.IssueDate,
                TermsAndConditions = entity.TermsAndConditions,
                CreatedBy = entity.CreatedBy,
                CreatedOn = entity.CreatedOn,
                UpdatedBy = entity.UpdatedBy,
                UpdatedOn = entity.UpdatedOn,
                CompanyId = entity.companyId
            };
        }
    }
}
