using HIT.BLL.Interfaces.Policy;
using HIT.Common.DTOs.Policy;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces;
using HIT.DAL.Interfaces.Policy;
using HIT.DAL.Models.Policy;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Policy
{
    public class LeaveTypeService : ILeaveTypeService
    {
        private readonly ILeaveTypeRepository _leaveTypeRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public LeaveTypeService(ILeaveTypeRepository leaveTypeRepository , IHttpContextAccessor httpContextAccessor, ITokenHelper tokenHelper)
        {
            _leaveTypeRepository = leaveTypeRepository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
        }

        public async Task<(bool IsSuccess, LeaveTypeDto? Data, string Message)> SaveOrUpdateAsync(LeaveTypeCreateDto dto)
        {
            int companyId = GetCurrentCompanyId();

            if (string.IsNullOrWhiteSpace(dto.LeaveName))
                throw new ArgumentException("Leave name is required.");

            int currentUserId = GetCurrentUserId();



            if (dto == null)
                return (false, null, "Leave Type cannot be null.");

         

            if (string.IsNullOrWhiteSpace(dto.LeaveCode))
                return (false, null, "Leave code is required.");

            

            try
            {
                var model = new LeaveTypeMaster
                {
                    LeaveName = dto.LeaveName,
                    LeaveCode = dto.LeaveCode,
                    IsPaid = dto.IsPaid,
                    IsCarryForwardAllowed = dto.IsCarryForwardAllowed,
                    MaxCarryForwardLimit = dto.MaxCarryForwardLimit,
                    MaxLeavesPerYear = dto.MaxLeavesPerYear,
                    MinServiceMonthsRequired = dto.MinServiceMonthsRequired,
                    AllowDuringNoticePeriod = dto.AllowDuringNoticePeriod,
                    AllowOnHolidays = dto.AllowOnHolidays,
                    AllowOnWeekends = dto.AllowOnWeekends,
                    AllowHalfDay = dto.AllowHalfDay,
                    GenderSpecific = dto.GenderSpecific,
                    ApplicableGender = dto.ApplicableGender,
                    IsRoleRestricted = dto.IsRoleRestricted,
                    CreatedBy = currentUserId,
                    CreatedOn = DateTime.Now,
                    CompanyId = companyId,
                    IsActive = dto.IsActive
                };

                var savedRecord = await _leaveTypeRepository.SaveOrUpdateAndFetchAsync(model);

                if (savedRecord != null)
                {
                    var responseDto = new LeaveTypeDto
                    {
                        LeaveTypeId = savedRecord.LeaveTypeId,
                        LeaveName = savedRecord.LeaveName,
                        LeaveCode = savedRecord.LeaveCode,
                        IsPaid = savedRecord.IsPaid,
                        IsCarryForwardAllowed = savedRecord.IsCarryForwardAllowed,
                        MaxCarryForwardLimit = savedRecord.MaxCarryForwardLimit,
                        MaxLeavesPerYear = savedRecord.MaxLeavesPerYear,
                        MinServiceMonthsRequired = savedRecord.MinServiceMonthsRequired,
                        AllowDuringNoticePeriod = savedRecord.AllowDuringNoticePeriod,
                        AllowOnHolidays = savedRecord.AllowOnHolidays,
                        AllowOnWeekends = savedRecord.AllowOnWeekends,
                        AllowHalfDay = savedRecord.AllowHalfDay,
                        GenderSpecific = savedRecord.GenderSpecific,
                        ApplicableGender = savedRecord.ApplicableGender,
                        IsRoleRestricted = savedRecord.IsRoleRestricted,
                        CreatedOn = savedRecord.CreatedOn,
                        IsActive = savedRecord.IsActive,
                        CompanyId = savedRecord.CompanyId,
                        CreatedBy = savedRecord.CreatedBy,
                    };

                    return (true, responseDto, "Leave type saved successfully");
                }

                return (false, null, "Failed to save leave type");
            }
            catch (Exception ex)
            {
                return (false, null, $"Internal server error: {ex.Message}");
            }
        }

        public async Task<LeaveTypeRoleMapping> GetLeaveTypeRoleMappingByIdAsync(int mappingId)
        {
            int companyId = GetCurrentCompanyId(); // from token

            var mapping = await _leaveTypeRepository.GetLeaveTypeRoleMappingByIdAsync(mappingId, companyId);

            if (mapping == null)
                throw new KeyNotFoundException($"LeaveTypeRoleMapping with ID {mappingId} not found.");

            return mapping;
        }
        public async Task<(bool IsSuccess, LeaveTypeDto? Data, string Message)> UpdateLeaveTypeAsync(UpdateLeaveTypeDTO dto)
        {
            if (dto == null)
                return (false, null, "LeaveTypeUpdateDto cannot be null.");
            if (dto.LeaveTypeId <= 0)
                return (false, null, "LeaveTypeId must be valid for update.");

            int currentUserId = GetCurrentUserId();   // from token
            int companyId = GetCurrentCompanyId();    // from token

            try
            {
                // 🔹 Get existing record directly in service
                var existing = await _leaveTypeRepository
                    .GetLeaveTypeByIdAsync(dto.LeaveTypeId, companyId); // if you don’t have this, I’ll inline raw Query

                if (existing == null)
                    return (false, null, "Leave type not found.");

                // 🔹 Merge only provided fields
                existing.LeaveName = dto.LeaveName ?? existing.LeaveName;
                existing.LeaveCode = dto.LeaveCode ?? existing.LeaveCode;
                existing.IsPaid = dto.IsPaid ?? existing.IsPaid;
                existing.IsCarryForwardAllowed = dto.IsCarryForwardAllowed ?? existing.IsCarryForwardAllowed;
                existing.MaxCarryForwardLimit = dto.MaxCarryForwardLimit ?? existing.MaxCarryForwardLimit;
                existing.MaxLeavesPerYear = dto.MaxLeavesPerYear ?? existing.MaxLeavesPerYear;
                existing.MinServiceMonthsRequired = dto.MinServiceMonthsRequired ?? existing.MinServiceMonthsRequired;
                existing.AllowDuringNoticePeriod = dto.AllowDuringNoticePeriod ?? existing.AllowDuringNoticePeriod;
                existing.AllowOnHolidays = dto.AllowOnHolidays ?? existing.AllowOnHolidays;
                existing.AllowOnWeekends = dto.AllowOnWeekends ?? existing.AllowOnWeekends;
                existing.AllowHalfDay = dto.AllowHalfDay ?? existing.AllowHalfDay;
                existing.GenderSpecific = dto.GenderSpecific ?? existing.GenderSpecific;
                existing.ApplicableGender = dto.ApplicableGender ?? existing.ApplicableGender;
                existing.IsRoleRestricted = dto.IsRoleRestricted ?? existing.IsRoleRestricted;
                existing.IsActive = dto.IsActive ?? existing.IsActive;

                existing.UpdatedBy = currentUserId;
                existing.UpdatedOn = DateTime.Now;
                existing.CompanyId = companyId;

                // 🔹 Save using your existing repo method
                var savedRecord = await _leaveTypeRepository.UpdateLeaveTypeAsync(existing);

                if (savedRecord == null)
                    return (false, null, "Failed to update leave type");

                // 🔹 Inline DTO mapping (no MapToDto call)
                var responseDto = new LeaveTypeDto
                {
                    LeaveTypeId = savedRecord.LeaveTypeId,
                    LeaveName = savedRecord.LeaveName,
                    LeaveCode = savedRecord.LeaveCode,
                    IsPaid = savedRecord.IsPaid,
                    IsCarryForwardAllowed = savedRecord.IsCarryForwardAllowed,
                    MaxCarryForwardLimit = savedRecord.MaxCarryForwardLimit,
                    MaxLeavesPerYear = savedRecord.MaxLeavesPerYear,
                    MinServiceMonthsRequired = savedRecord.MinServiceMonthsRequired,
                    AllowDuringNoticePeriod = savedRecord.AllowDuringNoticePeriod,
                    AllowOnHolidays = savedRecord.AllowOnHolidays,
                    AllowOnWeekends = savedRecord.AllowOnWeekends,
                    AllowHalfDay = savedRecord.AllowHalfDay,
                    GenderSpecific = savedRecord.GenderSpecific,
                    ApplicableGender = savedRecord.ApplicableGender,
                    IsRoleRestricted = savedRecord.IsRoleRestricted,
                   // CreatedOn = savedRecord.CreatedOn,
                   // CreatedBy = savedRecord.CreatedBy,
                    UpdatedBy = savedRecord.UpdatedBy,
                    UpdatedOn = savedRecord.UpdatedOn,
                    IsActive = savedRecord.IsActive,
                    CompanyId = savedRecord.CompanyId
                };

                return (true, responseDto, "Leave type updated successfully");
            }
            catch (Exception ex)
            {
                return (false, null, $"Internal server error: {ex.Message}");
            }
        }

        public async Task<LeaveTypeMaster?> GetLeaveTypeByIdAsync(int leaveTypeId)
        {
            int companyId = GetCurrentCompanyId(); // from token
            return await _leaveTypeRepository.GetLeaveTypeByIdAsync(leaveTypeId, companyId);
        }
        public async Task<IEnumerable<LeaveTypeMaster>> GetAllLeaveTypesAsync()
        {
            int companyId = GetCurrentCompanyId(); // ✅ from token

            try
            {
                var leaveTypes = await _leaveTypeRepository.GetAllAsync(companyId);

                if (leaveTypes == null || !leaveTypes.Any())
                {
                    // Optional: you can return an empty list or log info
                    Console.WriteLine($"No leave types found for CompanyId: {companyId}");
                    return Enumerable.Empty<LeaveTypeMaster>();
                }

                return leaveTypes;
            }
            catch (SqlException sqlEx)
            {
                // Database-specific error logging
                Console.WriteLine($"SQL Exception while fetching leave types for CompanyId {companyId}: {sqlEx.Message}");
                throw new Exception("A database error occurred while retrieving leave types.", sqlEx);
            }
            catch (Exception ex)
            {
                // Generic error logging
                Console.WriteLine($"Unexpected error while fetching leave types for CompanyId {companyId}: {ex.Message}");
                throw new Exception("An unexpected error occurred while retrieving leave types.", ex);
            }
        }
        public async Task<(bool isSuccess, string message)> DeleteLeaveTypeAsync(int leaveTypeId)
        {
            int companyId = GetCurrentCompanyId(); // ✅ from token

            try
            {
                var result = await _leaveTypeRepository.DeleteLeaveTypeAsync(leaveTypeId, companyId);
                if (result)
                    return (true, "Leave type deleted successfully.");

                return (false, "Leave type not found or already deleted for your company.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Service Error in DeleteLeaveTypeAsync: {ex.Message}");
                return (false, "Something went wrong while deleting the leave type.");
            }
        }

        public async Task<IEnumerable<LeaveTypeMaster>> GetActiveLeaveTypesAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId(); // ✅ from token
                return await _leaveTypeRepository.GetActiveLeaveTypesAsync(companyId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Service Error in GetActiveLeaveTypesAsync: {ex.Message}");
                throw new Exception("Something went wrong while retrieving active leave types.", ex);
            }
        }

        public async Task<bool> MapLeaveTypeToRoleAsync(int leaveTypeId, int roleId)
        {
            try
            {
                int companyId = GetCurrentCompanyId(); // from token
                return await _leaveTypeRepository.MapLeaveTypeToRoleAsync(leaveTypeId, roleId, companyId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Service Error in MapLeaveTypeToRoleAsync: {ex.Message}");
                return false;
            }
        }
        public async Task<bool> UpdateLeaveTypeRoleMappingAsync(int mappingId, int leaveTypeId, int roleId)
        {
            try
            {
                int companyId = GetCurrentCompanyId(); // from token
                return await _leaveTypeRepository.UpdateLeaveTypeRoleMappingAsync(mappingId, leaveTypeId, roleId, companyId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Service Error in UpdateLeaveTypeRoleMappingAsync: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteLeaveTypeRoleMappingAsync(int mappingId)
        {
            try
            {
                int companyId = GetCurrentCompanyId(); // from token
                return await _leaveTypeRepository.DeleteLeaveTypeRoleMappingAsync(mappingId, companyId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Service Error in DeleteLeaveTypeRoleMappingAsync: {ex.Message}");
                return false;
            }
        }
       
        public async Task<IEnumerable<LeaveTypeRoleMapping>> GetAllLeaveTypeRoleMappingsAsync()
        {
            int companyId = GetCurrentCompanyId(); // fetch from token/session
            return await _leaveTypeRepository.GetAllLeaveTypeRoleMappingsAsync(companyId);
        }
        public async Task<IEnumerable<LeaveTypeRoleMappingViewRequest>> GetLeaveTypesByRoleIdAsync(int roleId)
        {
            var viewModels = await _leaveTypeRepository.GetLeaveTypesByRoleIdAsync(roleId);

            // Debug: Log result count
            Console.WriteLine($"[Service] Retrieved {viewModels.Count()} records from repository for RoleID: {roleId}");

            if (viewModels == null || !viewModels.Any())
            {
                Console.WriteLine("[Service] No records found.");
                return Enumerable.Empty<LeaveTypeRoleMappingViewRequest>();
            }

            return viewModels.Select(vm => new LeaveTypeRoleMappingViewRequest
            {
                LeaveTypeId = vm.LeaveTypeId,
                LeaveTypeName = vm.LeaveTypeName,
                RoleName = vm.RoleName
            });
        }
        public async Task<(bool, string)> MapLeaveTypeToLocationAsync(LeaveTypeLocationMappingRequest request)
        {
            if (request == null || request.LeaveTypeId <= 0 || request.LocationId <= 0)
                return (false, "Invalid request data.");

            int companyId = GetCurrentCompanyId(); // from token

            var success = await _leaveTypeRepository.MapLeaveTypeToLocationAsync(
                request.LeaveTypeId,
                request.LocationId,
                companyId
            );

            return success
                ? (true, "Leave type successfully mapped to location.")
                : (false, "Failed to map leave type to location or mapping already exists.");
        }
        public async Task<bool> UpdateLeaveTypeLocationMappingAsync(int mappingId, UpdateLeaveTypeLocationDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            int companyId = GetCurrentCompanyId(); // from token

            return await _leaveTypeRepository.UpdateLeaveTypeLocationMappingAsync(
                mappingId,
                dto.LeaveTypeId,
                dto.LocationId,
                companyId
            );
        }
        public async Task<bool> DeleteLeaveTypeLocationMappingAsync(int mappingId)
        {
            if (mappingId <= 0)
                throw new ArgumentException("Invalid Mapping ID.");

            int companyId = GetCurrentCompanyId(); // from token

            return await _leaveTypeRepository.DeleteLeaveTypeLocationMappingAsync(mappingId, companyId);
        }
        public async Task<IEnumerable<LeaveTypeLocationMappingDto>> GetAllMappingsAsync()
        {
            int companyId = GetCurrentCompanyId(); // pull from JWT claims

            var dalMappings = await _leaveTypeRepository.GetAllMappingsAsync(companyId);

            var dtoList = dalMappings.Select(mapping => new LeaveTypeLocationMappingDto
            {
                MappingId = mapping.MappingId,
                LeaveTypeId = mapping.LeaveTypeId,
                LeaveName = mapping.LeaveName,
                WorkLocationId = mapping.LocationId,
                WorkLocationName = mapping.WorkLocationName,
                CompanyId=mapping.CompanyId,
            });

            return dtoList;
        }

        public async Task<LeaveTypeLocationMappingDto?> GetMappingByIdAsync(int mappingId)
        {
            var result = await _leaveTypeRepository.GetMappingByIdAsync(mappingId);

            if (result == null)
                return null;

            return new LeaveTypeLocationMappingDto
            {
                MappingId = result.MappingId,
                LeaveTypeId = result.LeaveTypeId,
                LeaveName = result.LeaveName,
                WorkLocationId = result.LocationId,
                WorkLocationName = result.WorkLocationName,
                CompanyId=result.CompanyId,
            };
        }
        public async Task<IEnumerable<LeaveTypeLocationMappingDto>> GetLeaveTypesByLocationIdAsync(int locationId)
        {
            try
            {
                var mappings = await _leaveTypeRepository.GetLeaveTypesByLocationIdAsync(locationId);

                // 🔍 DEBUG LOGGING START
                Console.WriteLine("===== DEBUG: Raw Mappings from Repository =====");
                foreach (var m in mappings)
                {
                    Console.WriteLine($"MappingId: {m.MappingId}, LeaveTypeId: {m.LeaveTypeId}, LeaveName: {m.LeaveName}, LocationId: {m.LocationId}, WorkLocationName: {m.WorkLocationName}");
                }
                Console.WriteLine("===== END DEBUG =====");
                // 🔍 DEBUG LOGGING END

                var result = mappings.Select(m => new LeaveTypeLocationMappingDto
                {
                    MappingId = m.MappingId,
                    LeaveTypeId = m.LeaveTypeId,
                    LeaveName = m.LeaveName,
                    WorkLocationId = m.LocationId,
                    WorkLocationName = m.WorkLocationName,
                    CompanyId=m.CompanyId
                }).ToList();

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine("🔥 ERROR: Failed to fetch leave types for the location");
                Console.WriteLine(ex.ToString());
                throw new Exception("Failed to fetch leave types for the location", ex);
            }
        }

       public async Task<bool> AddMappingAsync(LeaveTypeDepartmentMappingDto dto)
{
    if (dto.LeaveTypeId <= 0 || dto.DepartmentId <= 0)
        throw new ArgumentException("Invalid input.");

    int companyId = GetCurrentCompanyId(); // from token

    var model = new LeaveTypeDepartmentMappingModel
    {
        LeaveTypeId = dto.LeaveTypeId,
        DepartmentId = dto.DepartmentId
    };

    var result = await _leaveTypeRepository.AddLeaveTypeDepartmentMappingAsync(model, companyId);
    return result > 0;
}

        public async Task<bool> UpdateLeaveTypeDepartmentMappingAsync(int mappingId, UpdateLeaveTypeDepartmentDto model)
        {
            int companyId = GetCurrentCompanyId(); // fetch from token/session

            if (model.LeaveTypeId <= 0 || model.DepartmentId <= 0)
                throw new ArgumentException("Invalid LeaveTypeId or DepartmentId.");

            return await _leaveTypeRepository.UpdateLeaveTypeDepartmentMappingAsync(
                mappingId,
                model.LeaveTypeId,
                model.DepartmentId,
                companyId
            );
        }


        public async Task<List<LeaveTypeDepartmentMappingDetailsDto>> GetAllLeaveTypeDepartmentMappingsAsync()
        {
            int companyId = GetCurrentCompanyId(); // ✅ from JWT claims

            var mappings = await _leaveTypeRepository.GetAllLeaveTypeDepartmentMappingsAsync(companyId);

            return mappings.Select(x => new LeaveTypeDepartmentMappingDetailsDto
            {
                MappingId = x.MappingId,
                LeaveTypeId = x.LeaveTypeId,
                LeaveName = x.LeaveName,
                DepartmentId = x.DepartmentId,
                Name = x.Name,
                CompanyId = x.CompanyId
            }).ToList();
        }

        public async Task<IEnumerable<LeaveTypeDepartmentMappingDetailsDto>> GetLeaveTypeByDepartmentIdAsync(int departmentId)
        {
            int companyId = GetCurrentCompanyId(); // always resolve internally

            if (departmentId <= 0)
                throw new ArgumentException("Invalid Department ID");

            var mappings = await _leaveTypeRepository.GetByIdLeaveTypeDepartmentMappingAsync(departmentId, companyId);

            if (mappings == null || !mappings.Any())
                return Enumerable.Empty<LeaveTypeDepartmentMappingDetailsDto>();

            return mappings.Select(x => new LeaveTypeDepartmentMappingDetailsDto
            {
                MappingId = x.MappingId,
                LeaveTypeId = x.LeaveTypeId,
                LeaveName = x.LeaveName,
                DepartmentId = x.DepartmentId,
                Name = x.Name,
                CompanyId = x.CompanyId
            });
        }

        public async Task<bool> DeleteLeaveTypeDepartmentMappingAsync(int mappingId)
        {
            try
            {
                return await _leaveTypeRepository.DeleteLeaveTypeDepartmentMappingAsync(mappingId);
            }
            catch (Exception ex)
            {
                throw new Exception($"[Service] Failed to delete mapping with id {mappingId}", ex);
            }
        }

        public async Task<IEnumerable<LeaveTypeDepartmentMappingModel>> GetLeaveTypesByDepartmentIdAsync(int departmentId)
        {
            try
            {
                return await _leaveTypeRepository.GetLeaveTypesByDepartmentIdAsync(departmentId);
            }
            catch (Exception ex)
            {
                throw new Exception($"[Service] Error fetching leave types for department {departmentId}", ex);
            }
        }










        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);

            // Debug logging for claims
            var claims = _httpContextAccessor.HttpContext?.User?.Claims;
            if (claims != null)
            {
                Console.WriteLine("[DEBUG] Claims in HttpContext:");
                foreach (var c in claims)
                    Console.WriteLine($"{c.Type} = {c.Value}");
            }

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