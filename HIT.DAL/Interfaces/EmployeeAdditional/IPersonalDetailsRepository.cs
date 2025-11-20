using HIT.DAL.Models.EmployeeEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.EmployeeAdditional
{
    public interface IPersonalDetailsRepository
    {
        Task<bool> AddAsync(EmployeePersonalDetails model);
        Task<bool> UpdateAsync(EmployeePersonalDetails model);
        Task<EmployeePersonalDetails?> GetByEmployeeIdAsync(int employeeId , int companyId);
        Task<IEnumerable<EmployeePersonalDetails>> GetAllAsync(int companyId);


    }
}
