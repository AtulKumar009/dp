using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms.NominationDeclarationDTO;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Forms;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Forms
{
    public class NominationDeclarationService : INominationDeclarationService
    {
        private readonly INominationDeclarationRepository _repo;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public NominationDeclarationService(
            INominationDeclarationRepository repo,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper)
        {
            _repo = repo;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
        }

        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!companyId.HasValue) throw new UnauthorizedAccessException("Company context missing in token.");
            return companyId.Value;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                throw new UnauthorizedAccessException("User ID not found in token or invalid.");

            return userId;
        }

        public async Task<int> CreateNominationDeclarationAsync(NominationDeclarationRequestDTO request)
        {
            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            var model = new DAL.Models.Forms.NominationDeclarationModel.NominationDeclaration
            {
                EmployeeId = request.EmployeeId,
                FullName = request.FullName,
                Designation = request.Designation,
                Department = request.Department,
                DateOfJoining = request.DateOfJoining,

                NomineeName = request.NomineeName,
                Relationship = request.Relationship,
                NomineeDOB = request.NomineeDOB,
                NomineeAddress = request.NomineeAddress,
                NomineeContact = request.NomineeContact,

                CompanyId = companyId,
                CompanyName = request.CompanyName, // Optional if provided

                BenefitType = request.BenefitType,
                NomineeSharePercentage = request.NomineeSharePercentage,

                DeclarationDate = request.DeclarationDate,
                EmployeeSignature = request.EmployeeSignature,

                CreatedBy = userId,
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = 0,
                UpdatedOn = DateTime.MinValue
            };

            return await _repo.CreateNominationDeclarationAsync(model);
        }

        public async Task<NominationDeclarationResponseDTO> GetNominationDeclarationByIdAsync(int declarationId)
        {
            int companyId = GetCurrentCompanyId();
            var data = await _repo.GetNominationDeclarationById(declarationId, companyId);
            if (data == null) return null;
            return MapToDto(data);
        }

        public async Task<List<NominationDeclarationResponseDTO>> GetAllNominationDeclarationsAsync()
        {
            int companyId = GetCurrentCompanyId();
            var list = await _repo.GetAllNominationDeclarations(companyId);
            return list.Select(MapToDto).ToList();
        }

        private NominationDeclarationResponseDTO MapToDto(DAL.Models.Forms.NominationDeclarationModel.NominationDeclaration data)
        {
            return new NominationDeclarationResponseDTO
            {
                DeclarationId = data.DeclarationId,
                EmployeeId = data.EmployeeId,
                FullName = data.FullName,
                Designation = data.Designation,
                Department = data.Department,
                DateOfJoining = data.DateOfJoining,

                NomineeName = data.NomineeName,
                Relationship = data.Relationship,
                NomineeDOB = data.NomineeDOB,
                NomineeAddress = data.NomineeAddress,
                NomineeContact = data.NomineeContact,

                CompanyId = data.CompanyId,
                CompanyName = data.CompanyName,

                BenefitType = data.BenefitType,
                NomineeSharePercentage = data.NomineeSharePercentage,

                DeclarationDate = data.DeclarationDate,
                EmployeeSignature = data.EmployeeSignature,

                CreatedBy = data.CreatedBy,
                CreatedOn = data.CreatedOn,
                UpdatedBy = data.UpdatedBy,
                UpdatedOn = data.UpdatedOn
            };
        }
    }
}
