using HIT.DAL.Models.Forms;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Forms
{
    public interface IPayslipTemplateRepository
    {
        Task<PayslipTemplate> CreateAsync(PayslipTemplate entity);
        Task<List<PayslipTemplate>> GetAllAsync(int companyId);
        Task<PayslipTemplate?> GetByIdAsync(int templateId, int companyId);
        Task SetDefaultAsync(int templateId, int companyId);
        Task UpdateConfigAsync(int templateId, int companyId, string configJson);
    }
}