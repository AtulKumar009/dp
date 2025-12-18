using HIT.BLL.Interfaces.Forms;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.Forms;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Forms
{
    public class LetterMasterService : ILetterMasterService
    {
        private readonly ILetterMasterRepository _letterRepo;
        private readonly ILetterTypeRepository _typeRepo;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public LetterMasterService(
            ILetterMasterRepository letterRepo,
            ILetterTypeRepository typeRepo,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper)
        {
            _letterRepo = letterRepo;
            _typeRepo = typeRepo;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                throw new UnauthorizedAccessException("User ID not found or invalid.");

            return userId;
        }

        private int GetCurrentCompanyId()
        {
            var compId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!compId.HasValue)
                throw new UnauthorizedAccessException("CompanyId missing from token");

            return compId.Value;
        }

        // ------------------------- ADD LETTER ----------------------------
        public async Task<LetterMaster> AddLetterAsync(LetterMaster entity, IDbTransaction? transaction = null)
        {
            entity.CompanyId = GetCurrentCompanyId();
            entity.IssuedBy = GetCurrentUserId();
            entity.IssueDate = DateTime.UtcNow;

            var typeExists = await _typeRepo.GetByNameAsync(entity.LetterType, entity.CompanyId, transaction);

            if (typeExists == null)
            {
                var newType = new LetterTypeMaster
                {
                    LetterType = entity.LetterType,
                    CompanyId = entity.CompanyId,
                    Description = entity.LetterType
                };

                typeExists = await _typeRepo.AddAsync(newType, transaction);
            }

            return await _letterRepo.AddAsync(entity, transaction);
        }

        // ------------------------- GET BY ID -----------------------------
        public async Task<LetterMaster?> GetByIdAsync(int id)
        {
            int companyId = GetCurrentCompanyId();
            return await _letterRepo.GetByIdAsync(id, companyId);
        }

        // ------------------------- GET ALL ------------------------------
        public async Task<List<LetterMaster>> GetAllAsync()
        {
            int companyId = GetCurrentCompanyId();
            return await _letterRepo.GetAllAsync(companyId);
        }

        // ------------------------- FILTER LIST ---------------------------
        public async Task<List<LetterMaster>> GetByFiltersAsync(string? letterType, int? month, string? searchText)
        {
            int companyId = GetCurrentCompanyId();
            return await _letterRepo.GetByFiltersAsync(companyId, letterType, month, searchText);
        }

        // ------------------------- UPDATE LETTER -------------------------------
        public async Task<LetterMaster?> UpdateLetterAsync(LetterMaster entity, IDbTransaction? transaction = null)
        {
            entity.CompanyId = GetCurrentCompanyId();

            if (!string.IsNullOrEmpty(entity.LetterType))
            {
                var typeExists = await _typeRepo.GetByNameAsync(entity.LetterType, entity.CompanyId, transaction);
                if (typeExists == null)
                {
                    var newType = new LetterTypeMaster
                    {
                        LetterType = entity.LetterType,
                        CompanyId = entity.CompanyId
                    };
                    typeExists = await _typeRepo.AddAsync(newType, transaction);
                }
            }

            return await _letterRepo.UpdateAsync(entity, transaction);
        }

        // ------------------------- DELETE -------------------------------
        public async Task<bool> DeleteLetterAsync(int id, IDbTransaction? transaction = null)
        {
            int companyId = GetCurrentCompanyId();
            return await _letterRepo.DeleteAsync(id, companyId, transaction);
        }
    }
}
