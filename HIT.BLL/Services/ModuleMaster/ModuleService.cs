using HIT.BLL.Interfaces.ModuleMaster;
using HIT.Common.DTOs.ModuleMaster;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.ModuleMaster;
using HIT.DAL.Models.ModuleMaster;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace HIT.BLL.Services.ModuleMaster
{
    public class ModuleService : IModuleService
    {
        private readonly IModuleRepository _moduleRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public ModuleService(IModuleRepository moduleRepository, IHttpContextAccessor httpContextAccessor, ITokenHelper tokenHelper)
        {
            _moduleRepository = moduleRepository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
        }

        public async Task<ModuleModelResponse> CreateModuleAsync(ModuleModelRequest request)
        {
            int companyId = GetCurrentCompanyId();

            if (string.IsNullOrWhiteSpace(request.ModuleName))
                throw new ArgumentException("Module name is required.");

            var userName = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c =>
                    c.Type == ClaimTypes.Name ||
                    c.Type == "name" ||
                    c.Type.EndsWith("/name"))?.Value;

            if (string.IsNullOrWhiteSpace(userName))
                throw new ArgumentException("CreatedBy is required.");

            // Always override sensitive/system fields
            var model = new ModuleModel
            {
                ModuleName = request.ModuleName,
                Description = request.Description,
                IsActive = request.IsActive,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userName,
                CompanyId = companyId,
            };

            int moduleId = await _moduleRepository.CreateAsync(model);

            return new ModuleModelResponse
            {
                ModuleId = moduleId,
                ModuleName = model.ModuleName,
                Description = model.Description,
                IsActive = model.IsActive,
                CreatedAt = model.CreatedAt,
                CreatedBy = model.CreatedBy,
                CompanyId = model.CompanyId,
            };
        }

        public async Task<IEnumerable<ModuleModelResponse>> GetAllModulesAsync()
        {
            int companyId = GetCurrentCompanyId();

            var modules = await _moduleRepository.GetAllAsync(companyId);
            return modules.Select(m => new ModuleModelResponse
            {
                ModuleId = m.ModuleId,
                ModuleName = m.ModuleName,
                Description = m.Description,
                IsActive = m.IsActive,
                CreatedAt = m.CreatedAt,
                CreatedBy = m.CreatedBy,
                CompanyId = m.CompanyId
            });
        }




        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);

            // Debug logging for claims
            var claims = _httpContextAccessor.HttpContext?.User?.Claims;
            if (claims != null)
            {
                Console.WriteLine("[DEBUG] Claims in HttpContext:");
                foreach (var c in claims)
                    Console.WriteLine($"{c.Type} = {c.Value}");
            }

            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company context missing");

            return companyId.Value;
        }
    }
}
