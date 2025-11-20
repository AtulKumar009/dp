using HIT.BLL.Interfaces.StatusMaster;
using HIT.Common.DTOs.StatusMaster;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.StatusMaster;
using HIT.DAL.Models.Status;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.StatusMaster
{
    public class StatusMasterService :IStatusMasterService
    {
        private readonly IStatusMasterRespository _statusMasterRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public StatusMasterService(IStatusMasterRespository statusMasterRepository, IHttpContextAccessor httpContextAccessor, ITokenHelper tokenHelper)
        {
            _statusMasterRepository = statusMasterRepository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
        }

        public async Task<StatusMasterResponse> CreateStatusAsync(StatusMasterRequest request)
        {
           

            try
            {
                if (string.IsNullOrWhiteSpace(request.StatusName))
                    throw new ArgumentException("Status name is required.");

                int companyId = GetCurrentCompanyId();
                var userName = _httpContextAccessor.HttpContext?.User?
                   .Claims.FirstOrDefault(c =>
                   c.Type == ClaimTypes.Name ||
                   c.Type == "name" || c.Type.EndsWith("/name"))?.Value;
                if (string.IsNullOrWhiteSpace(userName))
                    throw new ArgumentException("CreatedBy is required.");


                var model = new StatusMasterModel
                {
                    StatusName = request.StatusName,
                    StatusCode = request.StatusCode,
                    CompanyId = companyId,
                    CreatedBy = userName,
                    IsActive = request.IsActive,
                    CreatedOn = DateTime.UtcNow

                };
                var statusId = await _statusMasterRepository.CreateStatusAsync(model);
                return new StatusMasterResponse
                {
                    StatusId = statusId,
                    StatusName = model.StatusName,
                    StatusCode = model.StatusCode,
                    CompanyId = model.CompanyId,
                    CreatedBy = model.CreatedBy,
                    IsActive = model.IsActive,
                    CreatedOn = model.CreatedOn 
                };


            }
            catch (Exception ex)
            {
                // Detailed logging
                Console.WriteLine("[ERROR] CreateStatusAsync failed:");
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);
                if (ex.InnerException != null)
                {
                    Console.WriteLine("[INNER EXCEPTION]");
                    Console.WriteLine(ex.InnerException.Message);
                    Console.WriteLine(ex.InnerException.StackTrace);
                }

                throw; // rethrow so middleware can return 500
            }
        }
        
        public async Task<List<StatusMasterResponse>> GetAllStatusByAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var statusMaster = await _statusMasterRepository.GetAllStatusesAsync(companyId);
                return statusMaster?.Select(MapToResponse).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetAllStatusesAsync failed:");
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);
                if (ex.InnerException != null)
                {
                    Console.WriteLine("[INNER EXCEPTION]");
                    Console.WriteLine(ex.InnerException.Message);
                    Console.WriteLine(ex.InnerException.StackTrace);
                }

                throw;
            }
        }
        private StatusMasterResponse MapToResponse(StatusMasterModel model)
        {
            return new StatusMasterResponse
            {
                StatusCode = model.StatusCode,
                CompanyId = model.CompanyId,
                StatusName = model.StatusName,
                StatusId = model.StatusId,
                CreatedBy = model.CreatedBy,
                IsActive = model.IsActive,
                CreatedOn = model.CreatedOn,


            };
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
