using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms.ExperienceLetterDTO;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.Forms.ExperienceLetterModel;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Forms
{
    public class ExperienceLetterService : IExperienceLetterService
    {
        private readonly IExperienceLetterRepository _experienceLetterRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly ICloudinaryService _cloudinaryService;

        public ExperienceLetterService(
            IExperienceLetterRepository experienceLetterRepository,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper,
            ICloudinaryService cloudinaryService
        )
        {
            _experienceLetterRepository = experienceLetterRepository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
            _cloudinaryService = cloudinaryService;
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

        // ✅ Get experience letter by Id
        public async Task<ExperienceLetterResponseDto?> GetExperienceLetterByIdAsync(int experienceLetterId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var letter = await _experienceLetterRepository.GetExperienceLetterByIdAsync(experienceLetterId, companyId);
                if (letter == null) return null;

                return MapToResponse(letter);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] ExperienceLetterService.GetExperienceLetterByIdAsync: " + ex.Message);
                throw;
            }
        }

        // ✅ Get all experience letters
        public async Task<List<ExperienceLetterResponseDto>> GetAllExperienceLetterAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var letters = await _experienceLetterRepository.GetAllExperienceLetterAsync(companyId);

                return letters.Select(MapToResponse).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] ExperienceLetterService.GetAllExperienceLetterAsync: " + ex.Message);
                throw;
            }
        }

        // ✅ Create experience letter with digital signature file
        public async Task<ExperienceLetterResponseDto> CreateExperienceLetterAsync(
            ExperienceLetterRequestDto request,
            IFormFile signatureFile)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request), "Experience letter request cannot be null");

            if (signatureFile == null || signatureFile.Length == 0)
                throw new ArgumentException("Digital signature file is required.");

            try
            {
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();

                // Upload signature to Cloudinary
                string digitalSignatureUrl;
                using (var stream = signatureFile.OpenReadStream())
                {
                    digitalSignatureUrl = await _cloudinaryService.UploadImageAsync(stream, signatureFile.FileName);
                }

                var experienceLetter = new ExperienceLetter
                {
                    OrganizationName = request.OrganizationName,
                    OrganizationAddress = request.OrganizationAddress,
                    EmployeeName = request.EmployeeName,
                    FatherName = request.FatherName,
                    Designation = request.Designation,
                    Department = request.Department,
                    StartDate = request.StartDate,
                    EndDate = request.EndDate,
                    IssueDate = request.IssueDate,
                    Remark = request.Remark,
                    ClosingRemark = request.ClosingRemark,
                    FinalWish = request.FinalWish,
                    AuthorizedPersonName = request.AuthorizedPersonName,
                    AuthorizedDesignation = request.AuthorizedDesignation,
                    DigitalSignatureUrl = digitalSignatureUrl, // Cloudinary URL
                    CompanyLogoUrl = request.CompanyLogoUrl,
                    CompanyId = companyId,
                    CreatedBy = userId,
                    CreatedOn = DateTime.UtcNow
                };

                int experienceLetterId = await _experienceLetterRepository.CreateExperienceLetterAsync(experienceLetter);
                experienceLetter.ExperienceLetterId = experienceLetterId;

                return MapToResponse(experienceLetter);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] ExperienceLetterService.CreateExperienceLetterAsync: " + ex.Message);
                throw;
            }
        }

        // ✅ Mapper: Entity → Response DTO
        private ExperienceLetterResponseDto MapToResponse(ExperienceLetter entity)
        {
            return new ExperienceLetterResponseDto
            {
                ExperienceLetterId = entity.ExperienceLetterId,
                OrganizationName = entity.OrganizationName,
                OrganizationAddress = entity.OrganizationAddress,
                EmployeeName = entity.EmployeeName,
                FatherName = entity.FatherName,
                Designation = entity.Designation,
                Department = entity.Department,
                StartDate = entity.StartDate,
                EndDate = entity.EndDate,
                IssueDate = entity.IssueDate,
                Remark = entity.Remark,
                ClosingRemark = entity.ClosingRemark,
                FinalWish = entity.FinalWish,
                AuthorizedPersonName = entity.AuthorizedPersonName,
                AuthorizedDesignation = entity.AuthorizedDesignation,
                DigitalSignatureUrl = entity.DigitalSignatureUrl,
                CompanyLogoUrl = entity.CompanyLogoUrl,
                CompanyId = entity.CompanyId,
                CreatedBy = entity.CreatedBy,
                CreatedOn = entity.CreatedOn,
                UpdatedBy = entity.UpdatedBy,
                UpdatedOn = entity.UpdatedOn
            };
        }
    }
}
