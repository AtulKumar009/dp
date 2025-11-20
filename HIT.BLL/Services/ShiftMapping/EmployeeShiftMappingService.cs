using HIT.BLL.Interfaces.ShiftMapping;
using HIT.Common.DTOs.ShiftMapping;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.ShiftMapping;
using HIT.DAL.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.ShiftMapping
{
    public class EmployeeShiftMappingService : IEmployeeShiftMappingService
    {
        private readonly IEmployeeShiftMappingRepository _repository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public EmployeeShiftMappingService(
            IEmployeeShiftMappingRepository repository,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper)
        {
            _repository = repository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
        }

        public async Task<EmployeeShiftMappingResponse> AssignShiftAsync(EmployeeShiftMappingRequest dto)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();

                var mappingId = await _repository.AssignShiftToEmployeeAsync(
                    dto.EmployeeId,
                    dto.ShiftId,
                    companyId,
                    userId,
                    dto.EffectiveFrom,
                    dto.EffectiveTo
                );

                var savedMapping = await _repository.GetByIdAsync(mappingId);
                if (savedMapping == null)
                    throw new Exception("Failed to save employee shift mapping");

                return MapToResponse(savedMapping);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in AssignShiftAsync: {ex.Message}\n{ex.StackTrace}");
                throw; // rethrow for higher-level handling
            }
        }

        public async Task<EmployeeShiftMappingResponse?> GetByIdAsync(int id)
        {
            try
            {
                var mapping = await _repository.GetByIdAsync(id);
                if (mapping == null) return null;
                return MapToResponse(mapping);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetByIdAsync: {ex.Message}\n{ex.StackTrace}");
                throw;
            }
        }

        public async Task<IEnumerable<EmployeeShiftMappingResponse>> GetByEmployeeAsync(int employeeId, DateTime? onDate = null)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var mappings = await _repository.GetByEmployeeAsync(employeeId, companyId, onDate);
                return mappings.Select(MapToResponse);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetByEmployeeAsync: {ex.Message}\n{ex.StackTrace}");
                throw;
            }
        }

        public async Task<IEnumerable<EmployeeShiftMappingResponse>> GetAllAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var mappings = await _repository.GetAllAsync(companyId);
                return mappings.Select(MapToResponse);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetAllAsync: {ex.Message}\n{ex.StackTrace}");
                throw;
            }
        }

        private EmployeeShiftMappingResponse MapToResponse(EmployeeShiftMapping mapping)
        {
            return new EmployeeShiftMappingResponse
            {
                EmployeeShiftMappingId = mapping.EmployeeShiftId,
                EmployeeId = mapping.EmployeeId,
                ShiftId = mapping.ShiftId,
                EffectiveFrom = mapping.EffectiveFrom,
                EffectiveTo = mapping.EffectiveTo,
                CompanyId = mapping.CompanyId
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
                throw new UnauthorizedAccessException("User ID not found in token or invalid");

            return userId;
        }
        public async Task<bool> CanMarkAttendanceAsync(int employeeId)
        {
            int companyId = GetCurrentCompanyId();
            var today = DateTime.UtcNow.Date;

            // Get today's shift for the employee
            var shiftMapping = (await _repository.GetByEmployeeAsync(employeeId, companyId, today))
                                .FirstOrDefault();

            if (shiftMapping == null)
                throw new Exception("No shift assigned for today.");

            // Define the allowed window (e.g., 30 minutes before shift start)
            var now = DateTime.UtcNow;
            var allowedStart = shiftMapping.EffectiveFrom.AddMinutes(-30); // 30 min early
            var allowedEnd = shiftMapping.EffectiveFrom.AddMinutes(15);    // 15 min late

            return now >= allowedStart && now <= allowedEnd;
        }
    }
}
