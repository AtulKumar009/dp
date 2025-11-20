using HIT.BLL.Interfaces.Attendance;
using HIT.Common.DTOs.Attendance;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Attendance;
using HIT.DAL.Models.Attendance;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Attendance
{
    public class EmployeeOTPermissionService : IEmployeeOTPermissionService
    {
        private readonly IEmployeeOTPermissionRepository _otRepo;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly ILogger<EmployeeOTPermissionService> _logger;

        public EmployeeOTPermissionService(
            IEmployeeOTPermissionRepository otRepo,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper,
            ILogger<EmployeeOTPermissionService> logger)
        {
            _otRepo = otRepo;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
            _logger = logger;
        }

        public async Task<EmployeeOTPermissionResponse?> GetByEmployeeIdAsync(int employeeId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var permission = await _otRepo.GetByEmployeeIdAsync(employeeId, companyId);
                if (permission == null) return null;

                return MapToResponse(permission);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching OT permission for EmployeeId={EmployeeId}", employeeId);
                throw new InvalidOperationException("Failed to retrieve OT permission. Please try again later.");
            }
        }

        public async Task<EmployeeOTPermissionResponse> CreateOrUpdateAsync(EmployeeOTPermissionRequest request)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                var model = new EmployeeOTPermission
                {
                    EmployeeId = request.EmployeeId,
                    CompanyId = companyId,
                    IsAllowed = request.IsAllowed,
                    MaxOTHoursPerDay = (decimal?)request.MaxOTHoursPerDay,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = GetCurrentUserId()
                };

                int id = await _otRepo.CreateOrUpdateAsync(model);
                model.Id = id;

                return MapToResponse(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating/updating OT permission for EmployeeId={EmployeeId}", request.EmployeeId);
                throw new InvalidOperationException("Failed to save OT permission. Please try again later.");
            }
        }

        // ===== UPDATE ONLY =====
        public async Task<EmployeeOTPermissionResponse> UpdateAsync(EmployeeOTPermissionUpdateRequest request)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                var model = new EmployeeOTPermission
                {
                    Id = request.Id, // Required for update
                    EmployeeId = request.EmployeeId,
                    CompanyId = companyId,
                    IsAllowed = request.IsAllowed,
                    MaxOTHoursPerDay = (decimal?)request.MaxOTHoursPerDay,
                    UpdatedBy = GetCurrentUserId(),
                    UpdatedAt = DateTime.UtcNow
                };

                int updatedId = await _otRepo.UpdateAsync(model);
                model.Id = updatedId;

                return MapToResponse(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating OT permission for Id={Id}", request.Id);
                throw new InvalidOperationException("Failed to update OT permission. Please try again later.");
            }
        }
        // ===== GET ALL BY COMPANY =====
        public async Task<List<EmployeeOTPermissionResponse>> GetAllByCompanyIdAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var permissions = await _otRepo.GetAllByCompanyIdAsync(companyId);
                var mapped = permissions.Select(MapToResponse).ToList();

                if (!mapped.Any())
                {
                    // Throw clear, human-readable exception
                    throw new InvalidOperationException("No OT permissions found for your company.");
                }

                return mapped;
            }
            catch (InvalidOperationException)
            {
                // Re-throw user-friendly exceptions without logging stack trace
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all OT permissions for CompanyId={CompanyId}");
                throw new InvalidOperationException("Failed to retrieve OT permissions. Please try again later.");
            }
        }

        // ===== HELPER METHODS =====
        private EmployeeOTPermissionResponse MapToResponse(EmployeeOTPermission model)
        {
            return new EmployeeOTPermissionResponse
            {
                Id = model.Id,
                EmployeeId = model.EmployeeId,
                CompanyId = model.CompanyId,
                IsAllowed = model.IsAllowed,
                MaxOTHoursPerDay = (double?)model.MaxOTHoursPerDay,
                CreatedAt = model.CreatedAt,
                CreatedBy = model.CreatedBy,
                UpdatedBy = model.UpdatedBy
            };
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
    }
}
