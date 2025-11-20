using HIT.DAL.Models.ESI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.ESI
{
    public interface IEmployeeESIDetailsRepository
    {
        
       // Task<EmployeeESIDetails> GetAllEmployeeESIDetailsAsync(int companyId);

        Task<int>CreateEmployeeESIDetails(EmployeeESIDetails employeeESIDetails);
        Task<int> UpdateEmployeeESIDetails(EmployeeESIDetails employeeESIDetails);

        Task<List<EmployeeESIDetails>> GetAllEmployeeESIDetailsAsync(int companyId);

        Task<EmployeeESIDetails?> GetEmployeeESIDetailsByIdAsync(int employeeESIId, int companyId);
        Task<EmployeeESIDetails?> GetEmployeeESIDetailsByEmployeeIdAsync(int employeeId, int companyId);




    }
}
