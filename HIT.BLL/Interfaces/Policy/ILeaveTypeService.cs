using HIT.Common.DTOs.Policy;
using HIT.DAL.Models.Policy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Policy
{
    public interface ILeaveTypeService
    {
        Task<(bool IsSuccess, LeaveTypeDto? Data, string Message)> SaveOrUpdateAsync(LeaveTypeCreateDto dto);
        Task<(bool IsSuccess, LeaveTypeDto? Data, string Message)> UpdateLeaveTypeAsync(UpdateLeaveTypeDTO dto);
        Task<IEnumerable<LeaveTypeMaster>> GetAllLeaveTypesAsync();
        Task<LeaveTypeMaster?> GetLeaveTypeByIdAsync(int leaveTypeId);
        Task<(bool isSuccess, string message)> DeleteLeaveTypeAsync(int leaveTypeId);


        //Active leave 
        Task<IEnumerable<LeaveTypeMaster>> GetActiveLeaveTypesAsync();
        Task<bool> MapLeaveTypeToRoleAsync(int leaveTypeId, int roleId);

        Task<bool> UpdateLeaveTypeRoleMappingAsync(int mappingId, int leaveTypeId, int roleId);

        Task<bool> DeleteLeaveTypeRoleMappingAsync(int mappingId);
        Task<IEnumerable<LeaveTypeRoleMapping>> GetAllLeaveTypeRoleMappingsAsync();
        Task<LeaveTypeRoleMapping> GetLeaveTypeRoleMappingByIdAsync(int mappingId);


        Task<IEnumerable<LeaveTypeRoleMappingViewRequest>> GetLeaveTypesByRoleIdAsync(int roleId);
        Task<(bool Success, string Message)> MapLeaveTypeToLocationAsync(LeaveTypeLocationMappingRequest request);
        Task<bool> UpdateLeaveTypeLocationMappingAsync(int mappingId, UpdateLeaveTypeLocationDto dto);
        Task<bool> DeleteLeaveTypeLocationMappingAsync(int mappingId);
        Task<IEnumerable<LeaveTypeLocationMappingDto>> GetAllMappingsAsync();
        Task<LeaveTypeLocationMappingDto?> GetMappingByIdAsync(int mappingId);
        Task<IEnumerable<LeaveTypeLocationMappingDto>> GetLeaveTypesByLocationIdAsync(int locationId);


        Task<bool> AddMappingAsync(LeaveTypeDepartmentMappingDto dto);
        Task<bool> UpdateLeaveTypeDepartmentMappingAsync(int mappingId, UpdateLeaveTypeDepartmentDto model);
        Task<List<LeaveTypeDepartmentMappingDetailsDto>> GetAllLeaveTypeDepartmentMappingsAsync();


      //  Task<IEnumerable<LeaveTypeDepartmentMappingDetailsDto>> GetLeaveTypeByDepartmentIdAsync(int departmentId);
        Task<bool> DeleteLeaveTypeDepartmentMappingAsync(int mappingId);
        Task<IEnumerable<LeaveTypeDepartmentMappingModel>> GetLeaveTypesByDepartmentIdAsync(int departmentId);
        Task<IEnumerable<LeaveTypeDepartmentMappingDetailsDto>> GetLeaveTypeByDepartmentIdAsync(int departmentId);








    }
}
