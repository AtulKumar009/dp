using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms.JobApplicationDTO;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.Forms.FieldMasterModel;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Forms
{
    public class FieldMasterService : IFieldMasterService
    {
        private readonly IFieldMasterRepository _fieldMasterRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public FieldMasterService(
            IFieldMasterRepository fieldMasterRepository,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper
        )
        {
            _fieldMasterRepository = fieldMasterRepository;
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

        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                throw new UnauthorizedAccessException("User ID not found in token or invalid.");

            return userId;
        }

        // ✅ Create Field Master
        public async Task<FieldMasterResponse> CreatefieldMasterAsync(FieldMasterRequest request)
        {
            try
            {
                if (request == null)
                    throw new ArgumentNullException(nameof(request));

                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();

                var fieldMaster = new FieldMaster
                {
                    FieldName = request.FieldName,
                    FieldType = request.FieldType,
                    IsRequired = request.IsRequired,
                    Placeholder = request.Placeholder,
                    CreatedBy = userId,
                    companyId = companyId,
                    CreatedOn = DateTime.UtcNow
                };

                int fieldId = await _fieldMasterRepository.CreateFieldMasterAsync(fieldMaster);
                fieldMaster.FieldId = fieldId;

                return MapToResponse(fieldMaster);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] FieldMasterService.CreateFieldMasterAsync: " + ex.Message);
                throw;
            }
        }

        // ✅ Get All Field Masters
        public async Task<List<FieldMasterResponse>> GetAllFieldMastersAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var fieldMasters = await _fieldMasterRepository.GetAllFieldMastersAsync(companyId);
                return fieldMasters.Select(MapToResponse).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] FieldMasterService.GetAllFieldMastersAsync: " + ex.Message);
                throw;
            }
        }

        // ✅ Get Field Master by Id
        public async Task<FieldMasterResponse?> GetFiledMasterByIdAsync(int fieldMasterId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var fieldMaster = await _fieldMasterRepository.GetFieldMasterByIdAsync(fieldMasterId, companyId);
                if (fieldMaster == null) return null;

                return MapToResponse(fieldMaster);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] FieldMasterService.GetFieldMasterByIdAsync: " + ex.Message);
                throw;
            }
        }

        // 🔹 Mapper: Entity → Response DTO
        private FieldMasterResponse MapToResponse(FieldMaster entity)
        {
            return new FieldMasterResponse
            {
                FieldId = entity.FieldId,
                FieldName = entity.FieldName,
                FieldType = entity.FieldType,
                IsRequired = entity.IsRequired,
                Placeholder = entity.Placeholder,
                CreatedBy = entity.CreatedBy,
                CreatedOn = entity.CreatedOn,
                UpdatedBy = entity.UpdatedBy,
                UpdatedOn = entity.UpdatedOn,
                companyId = entity.companyId
            };
        }
    }
}
