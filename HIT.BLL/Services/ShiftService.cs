using HIT.BLL.Interfaces;
using HIT.Common.DTOs.Shift;
using HIT.Common.Helpers;
using HIT.Common.Interfaces;
using HIT.Common.Exceptions;
using HIT.DAL.Interfaces;
using HIT.DAL.Models.ShiftModles;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services
{
    public class ShiftService : IShiftService
    {
        private readonly IShiftRepository _repo;
        private readonly IDepartmentRepository _deptRepo;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly ILogger<ShiftService> _logger;

        public ShiftService(
            IShiftRepository repo,
            IDepartmentRepository deptRepo,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper,
            ILogger<ShiftService> logger)
        {
            _repo = repo;
            _deptRepo = deptRepo;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
            _logger = logger;
        }

        // 🔹 Get current company from token
        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!companyId.HasValue)
            {
                _logger.LogWarning("Company context missing in token.");
                throw new UnauthorizedAccessException("Company context missing.");
            }
            return companyId.Value;
        }

        // 🔹 Get current user from token
        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                _logger.LogWarning("User ID missing or invalid in token.");
                throw new UnauthorizedAccessException("User ID not found in token or invalid.");
            }

            return userId;
        }

        // =========================
        // 🔹 Shift CRUD Operations
        // =========================

        public async Task<int> CreateShiftAsync(ShiftRequest request)
        {
            try
            {
                var shift = MapToEntity(request);
                return await _repo.CreateShiftAsync(shift, request.DepartmentIds);
            }
            catch (UserFriendlyException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating shift");
                throw new UserFriendlyException("Unable to create shift. Please try again or contact admin.");
            }
        }

        public async Task<bool> UpdateShiftAsync(int id, ShiftRequest request)
        {
            try
            {
                var shift = MapToEntity(request);
                return await _repo.UpdateShiftAsync(id, shift, request.DepartmentIds);
            }
            catch (UserFriendlyException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating shift with Id={id}");
                throw new UserFriendlyException("Unable to update shift. Please try again or contact admin.");
            }
        }

        public async Task<bool> DeleteShiftAsync(int id)
        {
            try
            {
                return await _repo.DeleteShiftAsync(id);
            }
            catch (UserFriendlyException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting shift with Id={id}");
                throw new UserFriendlyException("Unable to delete shift. Please try again or contact admin.");
            }
        }

        public async Task<ShiftResponse?> GetShiftByIdAsync(int id)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var shift = await _repo.GetShiftByIdAsync(id, companyId);
                if (shift == null)
                    throw new UserFriendlyException("Shift not found.");

                return MapToResponse(shift);
            }
            catch (UserFriendlyException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching shift by Id={id}");
                throw new UserFriendlyException("Unable to fetch shift details. Please try again or contact admin.");
            }
        }

        public async Task<List<ShiftResponse>> GetAllShiftAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var shifts = await _repo.GetAllShiftAsync(companyId);
                return shifts.Select(MapToResponse).ToList();
            }
            catch (UserFriendlyException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all shifts");
                throw new UserFriendlyException("Unable to fetch shifts. Please try again or contact admin.");
            }
        }

        // =========================
        // 🔹 Import/Export Operations
        // =========================

        public async Task<byte[]> ExportShiftAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var shifts = await _repo.GetAllShiftAsync(companyId);

                var exportList = shifts.Select(shift => new ShiftImportExportDTO
                {
                    ShiftName = shift.ShiftName,
                    ShiftStart = shift.ShiftStart,
                    ShiftEnd = shift.ShiftEnd,
                    IsShiftMarginEnabled = shift.IsShiftMarginEnabled,
                    MarginBeforeShift = shift.MarginBeforeShift ?? TimeSpan.Zero,
                    MarginAfterShift = shift.MarginAfterShift ?? TimeSpan.Zero,
                    IsCoreHoursEnabled = shift.IsCoreHoursEnabled,
                    CoreStart = shift.CoreStart,
                    CoreEnd = shift.CoreEnd,
                    IsWeekendBasedOnLocation = shift.IsWeekendBasedOnLocation,
                    HasShiftAllowance = shift.HasShiftAllowance,
                    ShiftAllowanceAmount = shift.ShiftAllowanceAmount,
                   
                    Departments = shift.DepartmentShifts.Select(ds => ds.DepartmentId.ToString()).ToList()
                }).ToList();

                return ExcelHelper.ExportToExcel(exportList, "Shifts");
            }
            catch (UserFriendlyException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting shifts");
                throw new UserFriendlyException("Unable to export shifts. Please try again or contact admin.");
            }
        }

        public async Task<ShiftResponse?> GetShiftByEmployeeIdAsync(int employeeId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var shift = await _repo.GetShiftByEmployeeIdAsync(employeeId, companyId);

                if (shift == null)
                    throw new UserFriendlyException("No active shift assigned to this employee.");

                return MapToResponse(shift);
            }
            catch (UserFriendlyException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching shift for EmployeeId={employeeId}");
                throw new UserFriendlyException("Unable to fetch employee shift. Please try again or contact admin.");
            }
        }

        public async Task<int[]> ImportShiftAsync(List<ShiftRequest> shifts)
        {
            try
            {
                var shiftEntities = shifts.Select(MapToEntity).ToList();
                return await _repo.BulkInsertShiftAsync(shiftEntities);
            }
            catch (UserFriendlyException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error importing shifts");
                throw new UserFriendlyException("Unable to import shifts. Please try again or contact admin.");
            }
        }

        // =========================
        // 🔹 Helper methods
        // =========================

        private Shift MapToEntity(ShiftRequest r)
        {
            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            return new Shift
            {
                ShiftName = r.ShiftName,
                ShiftStart = r.ShiftStart,
                ShiftEnd = r.ShiftEnd,
                IsShiftMarginEnabled = r.IsShiftMarginEnabled,
                MarginBeforeShift = r.MarginBeforeShift ?? TimeSpan.Zero,
                MarginAfterShift = r.MarginAfterShift ?? TimeSpan.Zero,
                IsCoreHoursEnabled = r.IsCoreHoursEnabled,
                CoreStart = r.CoreStart,
                CoreEnd = r.CoreEnd,
                IsWeekendBasedOnLocation = r.IsWeekendBasedOnLocation,
                HasShiftAllowance = r.HasShiftAllowance,
                ShiftAllowanceAmount = r.ShiftAllowanceAmount,
                CreatedBy = userId,
                CompanyId = companyId
            };
        }
        public async Task<int?> GetEmployeeShiftIdAsync(int employeeId, DateTime attendanceDate)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                // Look up the shift mapping for the given date
                var shiftMapping = await _repo.GetShiftByEmployeeIdAndDateAsync(employeeId, companyId, attendanceDate);

                if (shiftMapping == null)
                    return null; // No shift assigned

                return shiftMapping.Id; // Return only the Shift ID
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching shift ID for EmployeeId={employeeId} on {attendanceDate:yyyy-MM-dd}");
                throw new UserFriendlyException("Unable to fetch employee shift. Please try again or contact admin.");
            }
        }


        private ShiftResponse MapToResponse(Shift s) => new()
        {
            Id = s.Id,
            ShiftName = s.ShiftName,
            ShiftStart = s.ShiftStart,
            ShiftEnd = s.ShiftEnd,
            IsShiftMarginEnabled = s.IsShiftMarginEnabled,
            MarginBeforeShift = s.MarginBeforeShift,
            MarginAfterShift = s.MarginAfterShift,
            IsCoreHoursEnabled = s.IsCoreHoursEnabled,
            CoreStart = s.CoreStart,
            CoreEnd = s.CoreEnd,
            IsWeekendBasedOnLocation = s.IsWeekendBasedOnLocation,
            HasShiftAllowance = s.HasShiftAllowance,
            ShiftAllowanceAmount = s.ShiftAllowanceAmount,
          
            DepartmentIds = s.DepartmentShifts.Select(d => d.DepartmentId).ToList(),
            CompanyId = s.CompanyId,
            CreateBy = s.CreateBy,
            CreateAt = s.CreateAt
        };
    }
}
