using HIT.Common.DTOs.Forms;
using HIT.DAL.Models.Forms;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Forms
{
    public interface IPayslipTemplateService
    {
        Task<int> CreateAsync(PayslipTemplateRequest request);
        Task<List<PayslipTemplate>> GetAllAsync();
        Task<PayslipTemplate?> GetByIdAsync(int templateId);
        Task SetDefaultAsync(int templateId);
        Task UpdateConfigAsync(int templateId, string configJson);
    }
}