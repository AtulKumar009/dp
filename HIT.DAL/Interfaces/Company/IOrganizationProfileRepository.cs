using HIT.DAL.Models;
using HIT.DAL.Models.Company;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Company
{
    public interface IOrganizationProfileRepository
    {
        Task<int> CreateAsync(OrganizationProfile profile);
        Task<bool> UpdateFullAsync(OrganizationProfile profile);
        Task<bool> UpdatePartialAsync(int id, int companyId, Dictionary<string, object> changes);
        Task<OrganizationProfile?> GetByCompanyIdAsync(int companyId);
        Task<IEnumerable<OrganizationProfile>> GetAllAsync();
        Task<WorkLocation?> GetWorkLocationByIdAsync(int id);
    }
}
