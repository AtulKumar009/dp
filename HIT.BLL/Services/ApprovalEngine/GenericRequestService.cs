using HIT.BLL.Interfaces.ApprovalEngine;
using HIT.Common.DTOs.ApprovalEngine;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.ApplyLeave;
using HIT.DAL.Models.ApprovalEngine;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.ApprovalEngine
{
    public class GenericRequestService :IGenericRequestService
    {
        private readonly IGenericRequestRepository _genericRequestRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public GenericRequestService(IGenericRequestRepository genericRequestRepository, IHttpContextAccessor httpContextAccessor, ITokenHelper tokenHelper)
        {
            _genericRequestRepository = genericRequestRepository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
        }
        public async Task<List<GenericRequestWithDetailsResponse>> GetRequestsByEmployeeIdAsync(int employeeId)
        {
            try
            {
                Console.WriteLine($"[INFO] GetRequestsByEmployeeIdAsync called for EmployeeId: {employeeId}");

                int companyId = GetCurrentCompanyId();
                Console.WriteLine($"[INFO] CompanyId extracted from token: {companyId}");

                var requests = await _genericRequestRepository.GetRequestsByEmployeeIdAsync(employeeId, companyId);

                Console.WriteLine($"[INFO] Repository returned {requests?.Count ?? 0} records");

                if (requests == null || !requests.Any())
                {
                    Console.WriteLine($"[WARNING] No requests found for EmployeeId: {employeeId}, CompanyId: {companyId}");
                    return new List<GenericRequestWithDetailsResponse>();
                }

                var response = requests.Select(MapToDetailsResponse).ToList();
                Console.WriteLine($"[INFO] Successfully mapped {response.Count} request records");

                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetRequestsByEmployeeIdAsync failed for EmployeeId: {employeeId}");
                Console.WriteLine($"[ERROR] Exception: {ex.Message}");

                if (ex.InnerException != null)
                {
                    Console.WriteLine("[INNER EXCEPTION]");
                    Console.WriteLine(ex.InnerException.Message);
                    Console.WriteLine(ex.InnerException.StackTrace);
                }
                throw;
            }
        }

        private GenericRequestWithDetailsResponse MapToDetailsResponse(GenericRequestWithDetailsModel model)
        {
            return new GenericRequestWithDetailsResponse
            {
                GenericRequestId = model.GenericRequestId,
                RequestTypeId = model.RequestTypeId,
                EmployeeId = model.EmployeeId,
                CompanyId = model.CompanyId,
                StatusId = model.StatusId,
                CreatedOn = model.CreatedOn,
                IsActive = model.IsActive,
                RequestTypeName = model.RequestTypeName,
                RequestTypeCode = model.RequestTypeCode,
                ApprovalId = model.ApprovalId,
                ApproverId = model.ApproverId,
                ApprovalComments = model.ApprovalComments,
                ApprovalCreatedOn = model.ApprovalCreatedOn
            };
        }

        public async Task<GenericRequestMasterResponse> CreateGenericRequestAsync(GenericRequestMasterRequest genericRequestMasterRequest)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var userIdClaim = _httpContextAccessor.HttpContext?.User?
                    .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                    throw new UnauthorizedAccessException("User ID not found in token or invalid.");

                var model = new GenericRequestMaster
                {
                    RequestTypeId = genericRequestMasterRequest.RequestTypeId,
                    EmployeeId = userId,
                    CompanyId = companyId,
                    StatusId = genericRequestMasterRequest.StatusId,
                    ReferenceId = genericRequestMasterRequest.ReferenceId, // ✅ Store ReferenceId
                    CreatedOn = genericRequestMasterRequest.CreatedOn,
                    IsActive = genericRequestMasterRequest.IsActive,
                };

                Console.WriteLine($"[INFO] Creating GenericRequest with ReferenceId: {model.ReferenceId}");

                var genericrequestId = await _genericRequestRepository.CreateGeneraicMastersync(model);

                Console.WriteLine($"[INFO] ✅ Created GenericRequest Id: {genericrequestId}, ReferenceId: {model.ReferenceId}");

                return new GenericRequestMasterResponse
                {
                    GenericRequestId = genericrequestId,
                    RequestTypeId = model.RequestTypeId,
                    CompanyId = model.CompanyId,
                    EmployeeId = userId,
                    StatusId = model.StatusId,
                    ReferenceId = model.ReferenceId, // ✅ Return ReferenceId
                    CreatedOn = genericRequestMasterRequest.CreatedOn,
                    IsActive = genericRequestMasterRequest.IsActive,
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



        public async Task<List<GenericRequestMasterResponse>> GetAllGenericRequestsAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var genericRequest = await _genericRequestRepository.GetAllGenericRequestMastersAsync(companyId);
                return genericRequest?.Select(MapToResponse).ToList();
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

        public async Task<GenericRequestMasterResponse?> GetGenericRequestByIdAsync(int genericRequestId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                var model = await _genericRequestRepository.GetGenericRequestByIdAsync(genericRequestId, companyId);

                if (model == null)
                    return null;

                return MapToResponse(model);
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


        private GenericRequestMasterResponse MapToResponse(GenericRequestMaster model)
        {
            return new GenericRequestMasterResponse
            {
                GenericRequestId = model.GenericRequestId,
                RequestTypeId = model.RequestTypeId,
                EmployeeId = model.EmployeeId,
                CompanyId = model.CompanyId,
                ReferenceId= model.ReferenceId,
                UpdatedOn= model.UpdatedOn,
                StatusId = model.StatusId,
                CreatedOn = model.CreatedOn,
                IsActive = model.IsActive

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
