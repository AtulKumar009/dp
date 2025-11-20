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






    }
}
