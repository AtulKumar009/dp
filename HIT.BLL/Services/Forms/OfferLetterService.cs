using Dapper;
using System;
using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms.OfferLetterDTO;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.Forms;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Data;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Forms
{
    public class OfferLetterService : IOfferLetterService
    {
        private readonly IOfferLetterRepository _repo;
        private readonly IDbConnection _db;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly ILetterMasterService _letterMasterService;

        public OfferLetterService(
            IOfferLetterRepository repo,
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

        public async Task<OfferLetterResponseDto> CreateAsync(OfferLetterRequestDto dto, string? pdfUrl)
        {
            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            var entity = new OfferLetter
            {
                CandidateName = dto.CandidateName,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address,
                DateOfJoining = dto.DateOfJoining,
                IssuedDate = dto.IssuedDate,
                JobTitle = dto.JobTitle,
                EmploymentType = dto.EmploymentType,
                Salary = dto.Salary,
                Duration = dto.Duration,
                Department = dto.Department,
                CustomFieldsJson = dto.CustomFieldsJson,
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
                    LetterType = "OfferLetter",
                    CandidateName = saved.CandidateName,
                    PdfUrl = saved.PdfUrl,
                    Description = $"Offer Letter for {saved.CandidateName}",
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

        public async Task<OfferLetterResponseDto?> GetByIdAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id, GetCurrentCompanyId());
            return entity == null ? null : MapToResponse(entity);
        }

        public async Task<List<OfferLetterResponseDto>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync(GetCurrentCompanyId());
            var response = new List<OfferLetterResponseDto>();

            foreach (var item in list)
                response.Add(MapToResponse(item));

            return response;
        }

        public async Task<OfferLetterResponseDto?> UpdateAsync(OfferLetterUpdateRequestDto dto)
        {
            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            var entity = new OfferLetter
            {
                OfferId = dto.OfferId,
                CandidateName = dto.CandidateName,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address,
                DateOfJoining = dto.DateOfJoining,
                IssuedDate = dto.IssuedDate,
                JobTitle = dto.JobTitle,
                EmploymentType = dto.EmploymentType,
                Salary = dto.Salary,
                Duration = dto.Duration,
                Department = dto.Department,
                CustomFieldsJson = dto.CustomFieldsJson,
                PdfUrl = dto.PdfUrl,
                CompanyId = companyId,
                UpdatedBy = userId,
                UpdatedOn = DateTime.UtcNow
            };

            // ✅ OPEN CONNECTION FIRST
            if (_db.State != ConnectionState.Open)
                _db.Open();

            using var transaction = _db.BeginTransaction();
            try
            {
                var updated = await _repo.UpdateAsync(entity, transaction);
                transaction.Commit();
                return updated == null ? null : MapToResponse(updated);
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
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

        private static OfferLetterResponseDto MapToResponse(OfferLetter e)
        {
            return new OfferLetterResponseDto
            {
                OfferId = e.OfferId,
                CandidateName = e.CandidateName,
                Email = e.Email,
                Phone = e.Phone,
                Address = e.Address,
                DateOfJoining = e.DateOfJoining,
                IssuedDate = e.IssuedDate,
                JobTitle = e.JobTitle,
                EmploymentType = e.EmploymentType,
                Salary = e.Salary,
                Duration = e.Duration,
                Department = e.Department,
                CustomFieldsJson = e.CustomFieldsJson,
                PdfUrl = e.PdfUrl,
                CreatedBy = e.CreatedBy,
                CreatedOn = e.CreatedOn,
                UpdatedBy = e.UpdatedBy,
                UpdatedOn = e.UpdatedOn
            };
        }
    }
}
