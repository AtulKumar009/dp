using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms.FullFinalLetterDTO;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.Forms;
using HIT.DAL.Models.Forms.FullFinalLetterModel;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Forms
{
    public class FullFinalLetterService : IFullFinalLetterService
    {
        private readonly IFullFinalLetterRepository _repo;
        private readonly IDbConnection _db;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly ILetterMasterService _letterMasterService;

        public FullFinalLetterService(
            IFullFinalLetterRepository repo,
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
            var companyId = _tokenHelper
                .GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);

            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("CompanyId missing from token");

            return companyId.Value;
        }

        public async Task<FullFinalLetterResponseDTO> CreateAsync(
            FullFinalLetterRequestDTO dto,
            string? pdfUrl)
        {
            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            var entity = new FullFinalLetter
            {
                EmployeeId = dto.EmployeeId,
                EmployeeName = dto.EmployeeName,
                Email = dto.Email,
                Department = dto.Department,
                Designation = dto.Designation,
                DateOfJoining = dto.DateOfJoining,
                LastWorkingDay = dto.LastWorkingDay,
                GrossSalary = dto.GrossSalary,
                Deductions = dto.Deductions,
                PaymentDate = dto.PaymentDate,
                Remarks = dto.Remarks,
                IssueDate = dto.IssueDate,
                PdfUrl = pdfUrl,
                CompanyId = companyId,
                CreatedBy = userId,
                CreatedOn = DateTime.UtcNow
            };

            if (_db.State != ConnectionState.Open)
                _db.Open();

            using var transaction = _db.BeginTransaction();
            try
            {
                var saved = await _repo.AddAsync(entity, transaction);

                await _letterMasterService.AddLetterAsync(new LetterMaster
                {
                    LetterType = "FullFinalSettlement",
                    EmployeeId = saved.EmployeeId,
                    CandidateName = saved.EmployeeName,
                    PdfUrl = saved.PdfUrl,
                    Reason = saved.Remarks,
                    Description = $"Full & Final Settlement Letter for {saved.EmployeeName}",
                    CompanyId = companyId,
                    IssuedBy = userId,
                    IssueDate = DateTime.UtcNow
                }, transaction);

                transaction.Commit();

                // optional: fetch full entity from DB to get computed columns
                var fullSaved = await _repo.GetByIdAsync(saved.FullFinalId, companyId);

                return MapToResponse(fullSaved!);
            }
            catch
            {
                if (transaction?.Connection != null)
                    transaction.Rollback();

                throw;
            }
        }

        public async Task<FullFinalLetterResponseDTO?> GetByIdAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id, GetCurrentCompanyId());
            return entity == null ? null : MapToResponse(entity);
        }

        public async Task<List<FullFinalLetterResponseDTO>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync(GetCurrentCompanyId());
            var response = new List<FullFinalLetterResponseDTO>();

            foreach (var item in list)
                response.Add(MapToResponse(item));

            return response;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            int companyId = GetCurrentCompanyId();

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

        private static FullFinalLetterResponseDTO MapToResponse(FullFinalLetter e)
        {
            return new FullFinalLetterResponseDTO
            {
                FullFinalId = e.FullFinalId,
                EmployeeId = e.EmployeeId,
                EmployeeName = e.EmployeeName,
                Email = e.Email,
                Department = e.Department,
                Designation = e.Designation,
                DateOfJoining = e.DateOfJoining,
                LastWorkingDay = e.LastWorkingDay,
                GrossSalary = (decimal)e.GrossSalary,
                Deductions = e.Deductions,
                NetPayableAmount = (decimal)e.NetPayableAmount,
                PaymentDate = e.PaymentDate,
                Remarks = e.Remarks,
                IssueDate = e.IssueDate,
                PdfUrl = e.PdfUrl,
                CompanyId = e.CompanyId,
                CreatedBy = e.CreatedBy,
                CreatedOn = e.CreatedOn
            };
        }
    }
}
