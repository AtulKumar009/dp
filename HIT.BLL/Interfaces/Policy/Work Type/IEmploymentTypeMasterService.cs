using HIT.Common.DTOs.Policy.Work_Type;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Policy.Work_Type
{
    public interface IEmploymentTypeMasterService
    {
        Task <EmploymentTypeMasterResponse> CreateEmploymentTypeAsync(EmploymentTypeMasterRequest dto);
        Task<IEnumerable<EmploymentTypeMasterResponse>> GetAllEmploymentTypesAsync();
        Task<EmploymentTypeMasterResponse?> GetEmploymentTypeByIdAsync(int id);
        Task<bool> UpdateEmploymentTypeAsync(int id, EmploymentTypeMasterRequest dto);
    }
}
