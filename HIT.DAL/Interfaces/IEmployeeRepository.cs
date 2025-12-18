using HIT.DAL.Models.Attendance;
using HIT.DAL.Models.AttendanceCalculation;
using HIT.DAL.Models.EmployeeEntity;
using HIT.DAL.Models.RoleListMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace HIT.DAL.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<int> CreateAsync(Employee employee);
        Task<List<Employee>> GetAllByCompanyAsync(int companyId);
        Task<Employee?> GetByIdAsync(int id);
        Task<List<Employee>> GetAllAsync();
        Task<bool> UpdateAsync(Employee employee);         
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<Employee>> GetAllByCompanyIdAsync(int companyId);
        Task<Employee> GetEmployeeByIdAsync(int id , int companyId);
        Task<List<Employee>> GetAllEmployeeByCompanyIdAsync(int companyId);
        Task <List<Employee>> GetEmployeesByIdsAsync(IEnumerable<int> ids, int companyId);
        Task<Employee?> GetByCodeAsync(string employeeCode, int companyId);
        Task<List<Employee>> GetEmployeesByCodesAsync(IEnumerable<string> employeeCodes, int companyId);
        Task<Employee> GetByIdAsync(int id, int companyId);
        Task<EmployeeBasic> GetEmployeeBasicAsync(int id, int companyId);

        Task<int> CreateProfileImageforEmployee(EmployeeImage employeeImage);

        // Create / Replace profile image

        // Get active image (Profile, PAN, etc.)
        Task<EmployeeImage?> GetActiveEmployeeImageAsync(
            int employeeId,
            string imageCategory);

        // Get all images of an employee (HR view)
        Task<List<EmployeeImage>> GetEmployeeImagesAsync(
            int employeeId);

        // Update image URL (rare, but needed)
        Task<bool> UpdateEmployeeImageAsync(
            int employeeImageId,
            string imageUrl,
            int updatedBy);

        // Soft delete / deactivate image
        Task<bool> DeactivateEmployeeImageAsync(
            int employeeImageId,
            int updatedBy);

        Task<List<EmployeeImage>> GetActiveEmployeeImagesByEmployeeIdsAsync(
    IEnumerable<int> employeeIds,
    string imageCategory);




    }
}
