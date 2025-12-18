using HIT.BLL.DTOs.Forms;
using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms.OfferLetterDTO;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.Forms;
using HIT.DAL.Models.Forms.ConfirmationLetterModel;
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
    public class ConfirmationLetterService : IConfirmationLetterService
    {
        private readonly IConfirmationLetterRepository _repo;
        private readonly IDbConnection _db;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly ILetterMasterService _letterMasterService;

        public ConfirmationLetterService(
            IConfirmationLetterRepository repo,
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

        public async Task<ConfirmationLetterResponse> CreateAsync(ConfirmationLetterRequest dto, string? pdfUrl)
        {
            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            var entity = new ConfirmationLetter
            {
                EmployeeId = dto.EmployeeId,
                EmployeeName = dto.EmployeeName,
                Email = dto.Email,
                Designation = dto.Designation,
                DateOfJoining = dto.DateOfJoining ,
                ConfirmationDate = dto.ConfirmationDate,
                EmploymentType = dto.EmploymentType,
                Remarks = dto.Remarks,
                AuthorizedBy = dto.AuthorizedBy,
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
                    LetterType = "ConfirmationLetter",
                    EmployeeId = entity.EmployeeId,
                    CandidateName = saved.EmployeeName,
                    PdfUrl = saved.PdfUrl,
                    Reason = saved.Remarks,
                    Description = $"Confirmation Letter for {saved.EmployeeName}",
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

        public async Task<ConfirmationLetterResponse?> GetByIdAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id, GetCurrentCompanyId());
            return entity == null ? null : MapToResponse(entity);
        }

        public async Task<List<ConfirmationLetterResponse>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync(GetCurrentCompanyId());
            var response = new List<ConfirmationLetterResponse>();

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

        private static ConfirmationLetterResponse MapToResponse(ConfirmationLetter e)
        {
            return new ConfirmationLetterResponse
            {
                ConfirmationId = e.ConfirmationId,
                EmployeeId = e.EmployeeId,
                EmployeeName = e.EmployeeName,
                Email = e.Email,
                Designation = e.Designation,
                DateOfJoining = e.DateOfJoining,
                ConfirmationDate = e.ConfirmationDate,
                EmploymentType = e.EmploymentType,
                CompanyId = e.CompanyId,
                Remarks = e.Remarks,
                AuthorizedBy = e.AuthorizedBy,
                PdfUrl = e.PdfUrl,
                CreatedBy = e.CreatedBy,
                CreatedOn = e.CreatedOn
            };
        }
    }
}
