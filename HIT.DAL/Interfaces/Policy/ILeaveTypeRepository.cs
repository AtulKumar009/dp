using HIT.DAL.Models.Policy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Policy
{
    public interface ILeaveTypeRepository
    {
        // Leave Type Master CRUD
        Task<LeaveTypeMaster?> SaveOrUpdateAndFetchAsync(LeaveTypeMaster model);
        Task<LeaveTypeMaster?> UpdateLeaveTypeAsync(LeaveTypeMaster model);
        Task<LeaveTypeMaster?> GetLeaveTypeByIdAsync(int leaveTypeId, int companyId);
        //    Task<IEnumerable<LeaveTypeMaster>> GetAllAsync();
        //Task<bool> DeleteLeaveTypeAsync(int leaveTypeId);
        // Task<IEnumerable<LeaveTypeMaster>> GetActiveLeaveTypesAsync();
        Task<IEnumerable<LeaveTypeMaster>> GetActiveLeaveTypesAsync(int companyId);
        Task<LeaveTypeMaster?> GetByNameAsync(string leaveName, int companyId);

        Task<bool> MapLeaveTypeToRoleAsync(int leaveTypeId, int roleId, int companyId);
        // Task<bool> MapLeaveTypeToRoleAsync(int leaveTypeId, int roleId);

        Task<bool> UpdateLeaveTypeRoleMappingAsync(int mappingId, int leaveTypeId, int roleId, int companyId);
       // Task<bool> DeleteLeaveTypeRoleMappingAsync(int mappingId);
        Task<bool> DeleteLeaveTypeRoleMappingAsync(int mappingId, int companyId);

        Task<IEnumerable<LeaveTypeRoleMapping>> GetAllLeaveTypeRoleMappingsAsync(int companyId);

      Task<LeaveTypeRoleMapping> GetLeaveTypeRoleMappingByIdAsync(int mappingId , int companyId);
        Task<IEnumerable<LeaveTypeRoleMappingViewModel>> GetLeaveTypesByRoleIdAsync(int roleId);
        // Task<bool> MapLeaveTypeToLocationAsync(int leaveTypeId, int locationId);
        //   Task<bool> UpdateLeaveTypeLocationMappingAsync(int mappingId, int leaveTypeId, int locationId);
        // Task<bool> DeleteLeaveTypeLocationMappingAsync(int mappingId);
        Task<bool> DeleteLeaveTypeLocationMappingAsync(int mappingId, int companyId);
        Task<int> AddLeaveTypeDepartmentMappingAsync(LeaveTypeDepartmentMappingModel mapping, int companyId);
      //  Task<IEnumerable<LeaveTypeRoleMapping>> GetAllLeaveTypeRoleMappingsAsync(int companyId);
        //Task<IEnumerable<getLeaveTypeLocationMapping>> GetAllMappingsAsync();
        Task<getLeaveTypeLocationMapping?> GetMappingByIdAsync(int mappingId);
        Task<IEnumerable<getLeaveTypeLocationMapping>> GetLeaveTypesByLocationIdAsync(int locationId);

     //  Task<int> AddLeaveTypeDepartmentMappingAsync(LeaveTypeDepartmentMappingModel mapping);

       // Task<bool> UpdateLeaveTypeDepartmentMappingAsync(int mappingId, int leaveTypeId, int departmentId);
        Task<bool> UpdateLeaveTypeDepartmentMappingAsync(int mappingId, int leaveTypeId, int departmentId, int companyId);
        //Task<List<LeaveTypeDepartmentMappingModel>> GetAllLeaveTypeDepartmentMappingsAsync();
       // Task<IEnumerable<LeaveTypeDepartmentMappingModel>> GetByIdLeaveTypeDepartmentMappingAsync(int DepartmentId);
        Task<bool> DeleteLeaveTypeDepartmentMappingAsync(int mappingId);
        Task<IEnumerable<LeaveTypeDepartmentMappingModel>> GetLeaveTypesByDepartmentIdAsync(int departmentId);
        Task<IEnumerable<LeaveTypeMaster>> GetAllAsync(int companyId);
        Task<bool> DeleteLeaveTypeAsync(int leaveTypeId, int companyId);
        Task<bool> MapLeaveTypeToLocationAsync(int leaveTypeId, int locationId, int companyId);
        Task<bool> UpdateLeaveTypeLocationMappingAsync(int mappingId, int leaveTypeId, int locationId, int companyId);
        // Task<int> AddLeaveTypeDepartmentMappingAsync(LeaveTypeDepartmentMappingModel mapping, int companyId);

        Task<IEnumerable<getLeaveTypeLocationMapping>> GetAllMappingsAsync(int companyId);
        Task<List<LeaveTypeDepartmentMappingModel>> GetAllLeaveTypeDepartmentMappingsAsync(int companyId);
        Task<IEnumerable<LeaveTypeDepartmentMappingModel>> GetByIdLeaveTypeDepartmentMappingAsync(int departmentId, int companyId);













    }
}
