using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms.PromotionLetterDTO;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.Forms;
using HIT.DAL.Models.Forms.PromotionLetterModel;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Forms
{
    public class PromotionLetterService : IPromotionLetterService
    {
        private readonly IPromotionLetterRepository _repo;
        private readonly IDbConnection _db;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly ILetterMasterService _letterMasterService;

        public PromotionLetterService(
            IPromotionLetterRepository repo,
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

        public async Task<PromotionLetterResponseDTO> CreateAsync(PromotionLetterRequestDTO dto, string? pdfUrl)
        {
            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            var entity = new PromotionLetter
            {
                EmployeeId = dto.EmployeeId,
                EmployeeName = dto.EmployeeName,
                Email = dto.Email,
                Department = dto.Department,
                CurrentDesignation = dto.CurrentDesignation,
                NewDesignation = dto.NewDesignation,
                CurrentSalary = dto.CurrentSalary,
                NewSalary = dto.NewSalary,
                EffectiveFrom = dto.EffectiveFrom,
                IssueDate = dto.IssueDate,
                Reason = dto.Reason,
                TermsAndConditions = dto.TermsAndConditions,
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
                    LetterType = "PromotionLetter",
                    EmployeeId = entity.EmployeeId,
                    CandidateName = saved.EmployeeName,
                    PdfUrl = saved.PdfUrl,
                    Reason = saved.Reason,
                    Description = $"Promotion Letter for {saved.EmployeeName}",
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

        public async Task<PromotionLetterResponseDTO?> GetByIdAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id, GetCurrentCompanyId());
            return entity == null ? null : MapToResponse(entity);
        }

        public async Task<List<PromotionLetterResponseDTO>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync(GetCurrentCompanyId());
            var response = new List<PromotionLetterResponseDTO>();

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

        private static PromotionLetterResponseDTO MapToResponse(PromotionLetter e)
        {
            return new PromotionLetterResponseDTO
            {
                PromotionId = e.PromotionId,
                EmployeeId = e.EmployeeId,
                EmployeeName = e.EmployeeName,
                Email = e.Email,
                Department = e.Department,
                CurrentDesignation = e.CurrentDesignation,
                NewDesignation = e.NewDesignation,
                CurrentSalary = e.CurrentSalary,
                NewSalary = e.NewSalary,
                EffectiveFrom = e.EffectiveFrom,
                IssueDate = e.IssueDate,
                Reason = e.Reason,
                TermsAndConditions = e.TermsAndConditions,
                CompanyId = e.CompanyId,
                PdfUrl = e.PdfUrl,
                CreatedBy = e.CreatedBy,
                CreatedOn = e.CreatedOn
            };
        }
    }
}
