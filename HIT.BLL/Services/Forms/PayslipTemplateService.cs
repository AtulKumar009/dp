using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.Forms;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Forms
{
    public class PayslipTemplateService : IPayslipTemplateService
    {
        private readonly IPayslipTemplateRepository _repository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public PayslipTemplateService(
            IPayslipTemplateRepository repository,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper)
        {
            _repository = repository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
        }

        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company context missing");

            return companyId.Value;
        }

        public async Task<int> CreateAsync(PayslipTemplateRequest request)
        {
            var companyId = GetCurrentCompanyId();

            var entity = new PayslipTemplate
            {
                Name = request.Name,
                IsDefault = request.IsDefault,
                CompanyId = companyId
            };

            var result = await _repository.CreateAsync(entity);
            return result.TemplateId;
        }

        public async Task<List<PayslipTemplate>> GetAllAsync()
        {
            var companyId = GetCurrentCompanyId();
            return await _repository.GetAllAsync(companyId);
        }

        public async Task<PayslipTemplate?> GetByIdAsync(int templateId)
        {
            var companyId = GetCurrentCompanyId();
            return await _repository.GetByIdAsync(templateId, companyId);
        }

        public async Task SetDefaultAsync(int templateId)
        {
            var companyId = GetCurrentCompanyId();
            await _repository.SetDefaultAsync(templateId, companyId);
        }

        public async Task UpdateConfigAsync(int templateId, string configJson)
        {
            var companyId = GetCurrentCompanyId();

            if (string.IsNullOrWhiteSpace(configJson))
                throw new System.ArgumentException("ConfigJson is required");

            await _repository.UpdateConfigAsync(templateId, companyId, configJson);
        }
    }
}