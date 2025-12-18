using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms;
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
    public class AppointmentLetterService : IAppointmentLetterService
    {
        private readonly IAppointmentLetterRepository _repository;
        private readonly IDbConnection _db;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly ILetterMasterService _letterMasterService;

        public AppointmentLetterService(
    IAppointmentLetterRepository repository,
    IDbConnection db,
    IHttpContextAccessor httpContextAccessor,
    ITokenHelper tokenHelper,
    ILetterMasterService letterMasterService)
        {
            _repository = repository;
            _db = db;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
            _letterMasterService = letterMasterService;
        }

        // ---------------- HELPERS ----------------

        private int GetCurrentUserId()
        {
            var claim = _httpContextAccessor.HttpContext?.User?
                .FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(claim, out var userId))
                throw new UnauthorizedAccessException("Invalid user context");

            return userId;
        }

        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company context missing");

            return companyId.Value;
        }

        // ---------------- CREATE ----------------

        public async Task<AppointmentLetterResponseDto> CreateAsync(
            AppointmentLetterRequestDto dto,
            string? pdfUrl)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            var entity = new AppointmentLetter
            {
                EmployeeId = dto.EmployeeId,
                EmployeeName = dto.EmployeeName,
                Email = dto.Email,
                FatherName = dto.FatherName,

                DesignationId = dto.DesignationId,
                DepartmentId = dto.DepartmentId,
                DateOfJoining = dto.DateOfJoining,
                IssueDate = dto.IssueDate ?? DateTime.UtcNow,

                TermsAndConditions = dto.TermsAndConditions,
                AuthorizedPersonName = dto.AuthorizedPersonName,
                PdfUrl = pdfUrl,

                CompanyId = companyId,
                CreatedBy = userId,
                CreatedOn = DateTime.UtcNow,

                SalaryComponents = dto.GetSalaryComponents()
    .Select(sc => new SalaryComponent
    {
        ComponentName = sc.ComponentName,
        Amount = sc.Amount
    }).ToList()
            };

            if (_db.State != ConnectionState.Open)
                _db.Open();

            using var transaction = _db.BeginTransaction();
            try
            {
                var saved = await _repository.AddAsync(entity, transaction);
                await _letterMasterService.AddLetterAsync(new LetterMaster
                {
                    LetterType = "AppointmentLetter",
                    CandidateName = saved.EmployeeName, // or EmployeeName
                    EmployeeId = saved.EmployeeId,
                    PdfUrl = saved.PdfUrl,
                    Description = $"Appointment Letter for {saved.EmployeeName}",
                    CompanyId = companyId,
                    IssuedBy = userId,
                    IssueDate = saved.IssueDate ?? DateTime.UtcNow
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

        // ---------------- GET BY ID ----------------

        public async Task<AppointmentLetterResponseDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id, GetCurrentCompanyId());
            return entity == null ? null : MapToResponse(entity);
        }

        // ---------------- GET ALL ----------------

        public async Task<List<AppointmentLetterResponseDto>> GetAllAsync()
        {
            var list = await _repository.GetAllAsync(GetCurrentCompanyId());

            return list.Select(MapToResponse).ToList();
        }

        // ---------------- DELETE ----------------

        public async Task<bool> DeleteAsync(int id)
        {
            int companyId = GetCurrentCompanyId();

            if (_db.State != ConnectionState.Open)
                _db.Open();

            using var transaction = _db.BeginTransaction();
            try
            {
                var deleted = await _repository.DeleteAsync(id, companyId, transaction);
                transaction.Commit();
                return deleted;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        // ---------------- MAPPER ----------------

        private static AppointmentLetterResponseDto MapToResponse(AppointmentLetter e)
        {
            return new AppointmentLetterResponseDto
            {
                AppointmentId = e.AppointmentId,

                EmployeeId = e.EmployeeId,
                EmployeeName = e.EmployeeName,
                Email = e.Email,
                FatherName = e.FatherName,

                DesignationId = e.DesignationId,
                DepartmentId = e.DepartmentId,
                DateOfJoining = e.DateOfJoining,
                IssueDate = e.IssueDate,

                SalaryComponents = e.SalaryComponents?.Select(sc => new SalaryComponentDto
                {
                    ComponentName = sc.ComponentName,
                    Amount = sc.Amount
                }).ToList(),

                TermsAndConditions = e.TermsAndConditions,
                AuthorizedPersonName = e.AuthorizedPersonName,
                PdfUrl = e.PdfUrl,

                CreatedBy = e.CreatedBy,
                CreatedOn = e.CreatedOn
            };
        }
    }
}
