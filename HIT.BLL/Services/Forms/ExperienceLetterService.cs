using HIT.BLL.DTOs.Forms;
using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms.ExperienceLetterDTO;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.Forms;
using HIT.DAL.Models.Forms.ConfirmationLetterModel;
using HIT.DAL.Models.Forms.ExperienceLetterModel;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Forms
{
    public class ExperienceLetterService : IExperienceLetterService
    {
        private readonly IExperienceLetterRepository _repo;
        private readonly IDbConnection _db;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly ILetterMasterService _letterMasterService;

        public ExperienceLetterService(
            IExperienceLetterRepository repo,
            IDbConnection db,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper,
            ILetterMasterService letterMasterService)
        {
            _repo = repo;
            _db = db;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
            _letterMasterService = letterMasterService;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
                throw new UnauthorizedAccessException("Invalid UserId");

            return userId;
        }

        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("CompanyId missing from token");

            return companyId.Value;
        }

        public async Task<ExperienceLetterResponseDTO> CreateAsync(ExperienceLetterRequestDTO dto, string? pdfUrl)
        {
            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            var entity = new ExperienceLetter
            {
                EmployeeId = dto.EmployeeId,
                EmployeeName = dto.EmployeeName,
                Email = dto.Email,
                FatherName = dto.FatherName,
                Designation = dto.Designation,
                Department = dto.Department,
                DateOfJoining = dto.DateOfJoining,
                LastWorkingDay = dto.LastWorkingDay,
                Remarks = dto.Remarks,
                ClosingRemarks = dto.ClosingRemarks,
                FinalWish = dto.FinalWish,
                IssueDate = dto.IssueDate,
                AuthorizedPersonName = dto.AuthorizedPersonName,
                PdfUrl = pdfUrl,
                CompanyId = companyId,
                CreatedBy = userId,
                CreatedOn = DateTime.UtcNow
            };

            // ✅ Ensure connection is open
            if (_db.State != ConnectionState.Open)
                _db.Open();

            using var transaction = _db.BeginTransaction();
            try
            {
                // Use transaction in repo call
                var saved = await _repo.AddAsync(entity, transaction);

                // Optionally, make LetterMasterService transactional if it supports it
                await _letterMasterService.AddLetterAsync(new LetterMaster
                {
                    LetterType = "ExperienceLetter",
                    EmployeeId = entity.EmployeeId,
                    CandidateName = saved.EmployeeName,
                    PdfUrl = saved.PdfUrl,
                    Reason = saved.Remarks,
                    Description = $"Experience Letter for {saved.EmployeeName}",
                    CompanyId = companyId,
                    IssuedBy = userId,
                    IssueDate = DateTime.UtcNow
                }, transaction);

                transaction.Commit();
                return MapToResponse(saved);
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<ExperienceLetterResponseDTO?> GetByIdAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id, GetCurrentCompanyId());
            return entity == null ? null : MapToResponse(entity);
        }

        public async Task<List<ExperienceLetterResponseDTO>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync(GetCurrentCompanyId());
            var response = new List<ExperienceLetterResponseDTO>();

            foreach (var item in list)
                response.Add(MapToResponse(item));

            return response;
        }


        public async Task<bool> DeleteAsync(int id)
        {
            int companyId = GetCurrentCompanyId();

            // ✅ OPEN CONNECTION FIRST
            if (_db.State != ConnectionState.Open)
                _db.Open();

            using var transaction = _db.BeginTransaction();
            try
            {
                var deleted = await _repo.DeleteAsync(id, companyId, transaction);
                transaction.Commit();
                return deleted;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        private static ExperienceLetterResponseDTO MapToResponse(ExperienceLetter e)
        {
            return new ExperienceLetterResponseDTO
            {
                ExperienceLetterId = e.ExperienceLetterId,
                EmployeeId = e.EmployeeId,
                EmployeeName = e.EmployeeName,
                FatherName = e.FatherName,
                Department = e.Department,
                Email = e.Email,
                Designation = e.Designation,
                DateOfJoining = e.DateOfJoining,
                LastWorkingDay = e.LastWorkingDay,
                Remarks = e.Remarks,
                ClosingRemarks = e.ClosingRemarks,
                FinalWish = e.FinalWish,
                IssueDate = e.IssueDate,
                AuthorizedPersonName = e.AuthorizedPersonName,
                PdfUrl = e.PdfUrl,
                CompanyId = e.CompanyId,
                CreatedBy = e.CreatedBy,
                CreatedOn = e.CreatedOn
            };
        }
    }
}
