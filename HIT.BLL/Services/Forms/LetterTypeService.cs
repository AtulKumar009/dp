using HIT.BLL.Interfaces.Forms;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.Forms;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Forms
{
    public class LetterTypeService : ILetterTypeService
    {
        private readonly ILetterTypeRepository _repo;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public LetterTypeService(ILetterTypeRepository repo, IHttpContextAccessor httpContextAccessor, ITokenHelper tokenHelper)
        {
            _repo = repo;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
        }

        private int GetCurrentCompanyId()
        {
            var compId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!compId.HasValue) throw new UnauthorizedAccessException("CompanyId missing from token");
            return compId.Value;
        }

        public async Task<List<LetterTypeMaster>> GetAllAsync()
        {
            int companyId = GetCurrentCompanyId();
            return await _repo.GetAllAsync(companyId);
        }

        public async Task<LetterTypeMaster?> GetByIdAsync(int id)
        {
            int companyId = GetCurrentCompanyId();
            return await _repo.GetByIdAsync(id, companyId);
        }

        public async Task<LetterTypeMaster> AddAsync(LetterTypeMaster entity, IDbTransaction? transaction = null)
        {
            entity.CompanyId = GetCurrentCompanyId();
            return await _repo.AddAsync(entity, transaction);
        }

        public async Task<LetterTypeMaster?> UpdateAsync(LetterTypeMaster entity, IDbTransaction? transaction = null)
        {
            entity.CompanyId = GetCurrentCompanyId();
            return await _repo.UpdateAsync(entity, transaction);
        }

        public async Task<bool> DeleteAsync(int id, IDbTransaction? transaction = null)
        {
            int companyId = GetCurrentCompanyId();
            var existing = await _repo.GetByIdAsync(id, companyId, transaction);
            if (existing == null) return false;
            return await _repo.DeleteAsync(id, companyId, transaction);
        }
    }
}
