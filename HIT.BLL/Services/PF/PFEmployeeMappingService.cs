using HIT.BLL.Interfaces.PF;
using HIT.BLL.Mappers;
using HIT.Common.DTOs.PF;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.PF;
using Microsoft.AspNetCore.Http;
using HIT.Common.Validators;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.PF
{
    public class PFEmployeeMappingService :IPFEmployeeMappingService
    {

        private readonly IPFEmployeeMappingRepository _PFEmployeeMappingRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;


        public PFEmployeeMappingService(IPFEmployeeMappingRepository pFEmployeeMappingRepository , ITokenHelper tokenHelper ,  IHttpContextAccessor httpContextAccessor)
        {
             _PFEmployeeMappingRepository = pFEmployeeMappingRepository;
            _tokenHelper = tokenHelper;
            _httpContextAccessor = httpContextAccessor;

        }


        public async Task<PFEmployeeMappingResponse?> GetPFEmployeeMappingByIdAsync(int PFSettingsId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var entity = await _PFEmployeeMappingRepository.GetPFEmployeeMappingByIdAsync(PFSettingsId, companyId);

                if (entity == null)
                    return null;

                return PFEmployeeMappingMapper.ToResponse(entity);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetPFEmployeeMappingByIdAsync] ERROR: {ex.Message}");
                throw;
            }
        }


        public async Task<List<PFEmployeeMappingResponse>> GetAllPFEmployeeMappingAsync()
        {

            try
            {

                int companyId = GetCurrentCompanyId();
                var entities = await _PFEmployeeMappingRepository.GetAllPFEmployeeMappingAsync(companyId);

                if (entities == null || !entities.Any())
                    return new List<PFEmployeeMappingResponse>();

                return PFEmployeeMappingMapper.ToResponseList(entities);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetAllPFEmployeeMappingAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<createPFEmployeeMappingResponse> CreatePFEmployeeMappingAsync(createPFEmployeeMappingRequest request)
        {
           

            try
            {
                if (request == null) throw new ArgumentNullException(nameof(request));
                int companyId = GetCurrentCompanyId();
                var userName = _httpContextAccessor.HttpContext?.User?
                  .Claims.FirstOrDefault(c =>
                      c.Type == ClaimTypes.Name ||
                      c.Type == "name" ||
                      c.Type.EndsWith("/name"))?.Value;
                int UserId = GetCurrentUserId();
                if (string.IsNullOrWhiteSpace(userName))
                    throw new ArgumentException("CreatedBy is required.");
                PFEmployeeMappingValidator.ValidateCreate(request, companyId, userName);
                var entity = PFEmployeeMappingMapper.ToEntity(request, companyId, userName);
                var createId = await _PFEmployeeMappingRepository.CreatePFEmployeeMappingAsync(entity);


                entity.PFEmployeeMappingId = createId;

                return PFEmployeeMappingMapper.ToCreateResponse(entity);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CreatePFEmployeeMappingAsync] ERROR: {ex.Message}");
                throw;
            }


              
        }
        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                throw new UnauthorizedAccessException("User ID not found in token or invalid.");

            return userId;
        }

        public async Task<updatePFEmployeeMappingResponse> UpdatePFEmployeeMappingAsync(int id , updatePFEmployeeMappingRequest request)
        {
           
            try
            {
                int companyId = GetCurrentCompanyId();
                if (request == null)
                    throw new ArgumentNullException(nameof(request), "Request cannot be null.");

                var existing = await _PFEmployeeMappingRepository.GetPFEmployeeMappingByIdAsync(id, companyId);
                if (existing == null)
                    throw new KeyNotFoundException($"PFEmployeeMappingwith ID {id} not found.");
                var userName = _httpContextAccessor.HttpContext?.User?.Identity?.Name ?? "system";

                existing.UpdatedBy = userName;
                existing.UpdatedAt = DateTime.UtcNow;


                existing = PFEmployeeMappingMapper.ToEntity(request, existing);

                PFEmployeeMappingValidator.ValidateUpdate(existing);

                await _PFEmployeeMappingRepository.UpdatePFEmployeeMappingAsync(existing);
                return PFEmployeeMappingMapper.ToUpdateDto(existing);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UpdatePFEmployeeMappingAsync] ERROR: {ex.Message}");
                throw;
            }

        }




        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company context missing");
            return companyId.Value;
        }
    }
}
