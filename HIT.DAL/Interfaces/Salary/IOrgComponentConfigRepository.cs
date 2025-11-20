using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIT.DAL.Models.Salary;

namespace HIT.DAL.Interfaces.Salary
{
    public interface IOrgComponentConfigRepository
    {
        Task<IEnumerable<OrgComponentConfig>> GetComponentConfigsByOrgAsync(int orgId);
        Task<bool> BulkUpsertComponentConfigsAsync(List<OrgComponentConfig> components);
        Task<OrgComponentConfig> GetByIdAsync(int id);
        Task<OrgComponentConfig> UpdateByIdAsync(int id, OrgComponentConfig updatedEntity);
        Task<bool> DeleteByIdAsync(int id);
        Task<IEnumerable<OrgComponentConfig>> GetComponentConfigsByCompanyAsync(int companyId);
    }
}
