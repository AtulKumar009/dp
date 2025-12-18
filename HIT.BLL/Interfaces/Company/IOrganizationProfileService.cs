using HIT.Common.DTOs.Company;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Company
{
    public interface IOrganizationProfileService
    {
        Task<OrganizationProfileResponse?> GetByCompanyAsync();
        Task<IEnumerable<OrganizationProfileResponse>> GetAllAsync();
        Task<int> SaveAsync(OrganizationProfileRequest request);
        Task<OrganizationProfileFullResponse?> GetFullAsync();
        Task<bool> UpdatePartialAsync(int id, OrganizationProfileUpdateRequest request);

    }
}
