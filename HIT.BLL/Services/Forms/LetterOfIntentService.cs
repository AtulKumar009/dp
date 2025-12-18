using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms.LetterOfIntentDTO;
using HIT.Common.DTOs.Forms.OfferLetterDTO;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.Forms;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Forms
{
    public class LetterOfIntentService : ILetterOfIntentService
    {
        private readonly ILetterOfIntentRepository _repo;
        private readonly IDbConnection _db;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly ILetterMasterService _letterMasterService;

        public LetterOfIntentService(
            ILetterOfIntentRepository repo,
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

        public async Task<LetterOfIntentResponseDto> CreateAsync(
    LetterOfIntentRequestDto dto,
    string? pdfUrl)
        {
            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            var entity = new LetterOfIntent
            {
                CandidateName = dto.CandidateName,
                FatherName = dto.FatherName,
                Address = dto.Address,
                Email = dto.Email,
                Phone = dto.Phone,
                Position = dto.Position,
                Department = dto.Department,
                ProposedJoiningDate = dto.ProposedJoiningDate,
                Location = dto.Location,
                ProposedSalary = dto.ProposedSalary,
                Stipend = dto.Stipend,
                Duration = dto.Duration,
                PdfUrl = pdfUrl,

                CompanyId = companyId,

                // SYSTEM CONTROLLED
                IssueDate = DateTime.UtcNow,
                IsAccepted = false,
                AcceptedDate = null,

                CreatedBy = userId,
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = userId,
                UpdatedOn = DateTime.UtcNow
            };

            if (_db.State != ConnectionState.Open)
                _db.Open();

            using var transaction = _db.BeginTransaction();
            try
            {
                var saved = await _repo.AddAsync(entity, transaction);

                await _letterMasterService.AddLetterAsync(new LetterMaster
                {
                    LetterType = "LetterOfIntent",
                    CandidateName = saved.CandidateName,
                    PdfUrl = saved.PdfUrl,
                    Description = $"Letter of Intent for {saved.CandidateName}",
                    CompanyId = companyId,
                    IssuedBy = userId,
                    IssueDate = saved.IssueDate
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


        public async Task<LetterOfIntentResponseDto?> GetByIdAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id, GetCurrentCompanyId());
            return entity == null ? null : MapToResponse(entity);
        }

        public async Task<List<LetterOfIntentResponseDto>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync(GetCurrentCompanyId());
            var response = new List<LetterOfIntentResponseDto>();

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

        public async Task<bool> AcceptAsync(int loiId)
        {
            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            // Ensure LOI exists
            var loi = await _repo.GetByIdAsync(loiId, companyId);
            if (loi == null)
                throw new KeyNotFoundException("Letter of Intent not found");

            if (loi.IsAccepted)
                throw new InvalidOperationException("Letter of Intent already accepted");

            if (_db.State != ConnectionState.Open)
                _db.Open();

            using var transaction = _db.BeginTransaction();
            try
            {
                var accepted = await _repo.AcceptAsync(
                    loiId,
                    companyId,
                    userId,
                    DateTime.UtcNow,
                    transaction // ✅ pass the transaction here
                );

                if (!accepted)
                    throw new Exception("Failed to accept Letter of Intent");

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        private static LetterOfIntentResponseDto MapToResponse(LetterOfIntent e)
        {
            return new LetterOfIntentResponseDto
            {
                LOIId = e.LOIId,

                CandidateName = e.CandidateName,
                FatherName = e.FatherName,
                Address = e.Address,
                Email = e.Email,
                Phone = e.Phone,

                Position = e.Position,
                Department = e.Department,
                ProposedJoiningDate = e.ProposedJoiningDate,
                Location = e.Location,

                ProposedSalary = e.ProposedSalary,
                Stipend = e.Stipend,
                Duration = e.Duration,

                PdfUrl = e.PdfUrl,

                IssueDate = e.IssueDate,
                IsAccepted = e.IsAccepted,
                AcceptedDate = e.AcceptedDate,

                CreatedBy = e.CreatedBy,
                CreatedOn = e.CreatedOn,
                UpdatedBy = e.UpdatedBy,
                UpdatedOn = e.UpdatedOn
            };
        }
    }
    
}
