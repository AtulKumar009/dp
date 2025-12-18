using HIT.BLL.DTOs.Forms;
using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms.IncrementLetterDTO;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.Forms;
using HIT.DAL.Models.Forms.ConfirmationLetterModel;
using HIT.DAL.Models.Forms.IncrementLetterModel;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Forms
{
    public class IncrementLetterService : IIncrementLetterService
    {
        private readonly IIncrementLetterRepository _repo;
        private readonly IDbConnection _db;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly ILetterMasterService _letterMasterService;

        public IncrementLetterService(
            IIncrementLetterRepository repo,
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

        public async Task<IncrementLetterResponseDTO> CreateAsync(IncrementLetterRequestDTO dto, string? pdfUrl)
        {
            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            var entity = new IncrementLetter
            {
                EmployeeId = dto.EmployeeId,
                EmployeeName = dto.EmployeeName,
                Email = dto.Email,
                Designation = dto.Designation,
                Department = dto.Department,
                CurrentSalary = dto.CurrentSalary,
                IncrementAmount = dto.IncrementAmount,
                NewSalary = dto.CurrentSalary + dto.IncrementAmount,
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
                    LetterType = "IncrementLetter",
                    EmployeeId = entity.EmployeeId,
                    CandidateName = saved.EmployeeName,
                    PdfUrl = saved.PdfUrl,
                    Reason = saved.Reason,
                    Description = $"Increment Letter for {saved.EmployeeName}",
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

        public async Task<IncrementLetterResponseDTO?> GetByIdAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id, GetCurrentCompanyId());
            return entity == null ? null : MapToResponse(entity);
        }

        public async Task<List<IncrementLetterResponseDTO>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync(GetCurrentCompanyId());
            var response = new List<IncrementLetterResponseDTO>();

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

        private static IncrementLetterResponseDTO MapToResponse(IncrementLetter e)
        {
            return new IncrementLetterResponseDTO
            {
                IncrementId = e.IncrementId,
                EmployeeId = e.EmployeeId,
                EmployeeName = e.EmployeeName,
                Email = e.Email,
                Designation = e.Designation,
                Department = e.Department,
                CurrentSalary = e.CurrentSalary,
                IncrementAmount = e.IncrementAmount,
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
