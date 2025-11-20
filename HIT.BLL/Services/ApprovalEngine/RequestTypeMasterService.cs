using HIT.BLL.Interfaces.ApprovalMaster;
using HIT.Common.DTOs.ApprovalMaster;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.ApprovalEngine;
using HIT.DAL.Models.ApprovalEngine;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.ApprovalMaster
{
    public class RequestTypeMasterService:IRequestTypeMasterService 
    {
        private readonly IRequestTypeMasterRepository _repository;

        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public RequestTypeMasterService(IRequestTypeMasterRepository repository, IHttpContextAccessor httpContextAccessor, ITokenHelper tokenHelper)
        {
            _repository = repository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
        }

        public async Task<RequestTypeMasterResponse> CreateRequestTypeAsync(RequestTypeMasterRequest request)
        {
            try
            {
                if(string.IsNullOrWhiteSpace(request.RequestTypeName))
                    throw new ArgumentException("RequestTypeName is required.");
                int companyId = GetCurrentCompanyId();
                var userName = _httpContextAccessor.HttpContext?.User?
                  .Claims.FirstOrDefault(c =>
                  c.Type == ClaimTypes.Name ||
                  c.Type == "name" || c.Type.EndsWith("/name"))?.Value;
                if (string.IsNullOrWhiteSpace(userName))
                    throw new ArgumentException("CreatedBy is required.");

                var model = new RequestTypeMaster
                {
                    RequestTypeName = request.RequestTypeName,
                    RequestTypeCode = request.RequestTypeCode,
                    CompanyId = companyId,
                    CreatedBy = userName,
                    CreatedOn = DateTime.UtcNow,

                };
                var RequestTypeId = await _repository.CreateRequestTypeAsync(model);
                return new RequestTypeMasterResponse
                {
                    RequestTypeId = RequestTypeId,
                    RequestTypeName = request.RequestTypeName,
                    RequestTypeCode = request.RequestTypeCode,
                    CompanyId = companyId,
                    CreatedBy = userName,
                    CreatedOn = DateTime.UtcNow,
                };


            }
            catch (Exception ex)
            {
               
                if (ex.InnerException != null)
                {
                    Console.WriteLine("[INNER EXCEPTION]");
                    Console.WriteLine(ex.InnerException.Message);
                    Console.WriteLine(ex.InnerException.StackTrace);
                }

                throw; 
            }
        }


        public async Task<List<RequestTypeMasterResponse>> GetAllRequestTypesAsync()
        {
            try
            {
                int compnayId = GetCurrentCompanyId();
                
                var RequestTypeMaster = await _repository.GetAllRequestTypesAsync(compnayId);
                return RequestTypeMaster?.Select(MapToResponse).ToList();
            }
            catch (Exception ex)
            {
               
                if (ex.InnerException != null)
                {
                    Console.WriteLine("[INNER EXCEPTION]");
                    Console.WriteLine(ex.InnerException.Message);
                    Console.WriteLine(ex.InnerException.StackTrace);
                }

                throw;
            }
        }


        private RequestTypeMasterResponse MapToResponse(RequestTypeMaster model)
        {
            return new RequestTypeMasterResponse
            {
                RequestTypeId = model.RequestTypeId,
                RequestTypeName = model.RequestTypeName,
                RequestTypeCode = model.RequestTypeCode,
                CompanyId = model.CompanyId,
                CreatedBy = model.CreatedBy,
                UpdatedOn = model.UpdatedOn,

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
