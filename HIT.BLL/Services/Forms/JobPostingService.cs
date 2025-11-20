using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms.JobPostingDTO;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.Forms.JobPostingModel;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Forms
{
    public class JobPostingService : IJobPostingService
    {
        private readonly IJobPostingRepository _jobPostingRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public JobPostingService(
            IJobPostingRepository jobPostingRepository,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper)
        {
            _jobPostingRepository = jobPostingRepository;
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

        public async Task<int> CreateJobPostingAsync(JobPostingRequestDto request)
        {
            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            var jobPosting = new JobPosting
            {
                JobTitle = request.JobTitle,
                JobDescription = request.JobDescription,
                Location = request.Location,
                EmploymentType = request.EmploymentType,
                PostedOn = DateTime.UtcNow,
                ClosingDate = request.ClosingDate ?? DateTime.UtcNow,
                IsActive = request.IsActive,
                ExperienceRequired = request.ExperienceRequired,
                EducationRequired = request.EducationRequired,
                SkillsRequired = request.SkillsRequired,
                Department = request.Department,
                JobCategory = request.JobCategory,
                SalaryMin = request.SalaryMin,
                SalaryMax = request.SalaryMax,
                IsRemote = request.IsRemote,
                JobBenefits = request.JobBenefits,
                Tags = request.Tags,
                CompanyId = companyId,
                CreatedBy = userId,
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = 0,
                UpdatedOn = DateTime.MinValue
            };

            var createdJob = await _jobPostingRepository.CreateJobPostingAsync(jobPosting);
            return createdJob.JobId;
        }

        public async Task<JobPostingResponseDto?> GetJobPostingByIdAsync(int jobId)
        {
            int companyId = GetCurrentCompanyId();
            var job = await _jobPostingRepository.GetJobPostingById(jobId, companyId);
            return job == null ? null : MapToDto(job);
        }

        public async Task<IEnumerable<JobPostingResponseDto>> GetAllJobPostingsToApplyAsync()
        {
            int companyId = GetCurrentCompanyId();
            var jobs = await _jobPostingRepository.GetAllJobPostingAsync(companyId);

            return jobs?.Select(MapToDto).ToList() ?? new List<JobPostingResponseDto>();
        }

        private JobPostingResponseDto MapToDto(JobPosting job)
        {
            return new JobPostingResponseDto
            {
                JobId = job.JobId,
                JobTitle = job.JobTitle,
                JobDescription = job.JobDescription,
                Location = job.Location,
                EmploymentType = job.EmploymentType,
                PostedOn = job.PostedOn,
                ClosingDate = job.ClosingDate,
                IsActive = job.IsActive,
                ExperienceRequired = job.ExperienceRequired,
                EducationRequired = job.EducationRequired,
                SkillsRequired = job.SkillsRequired,
                Department = job.Department,
                JobCategory = job.JobCategory,
                SalaryMin = job.SalaryMin,
                SalaryMax = job.SalaryMax,
                IsRemote = job.IsRemote,
                JobBenefits = job.JobBenefits,
                Tags = job.Tags,
                CompanyId = job.CompanyId,
                CreatedBy = job.CreatedBy,
                CreatedOn = job.CreatedOn,
                UpdatedBy = job.UpdatedBy,
                UpdatedOn = job.UpdatedOn
            };
        }
    }
}
