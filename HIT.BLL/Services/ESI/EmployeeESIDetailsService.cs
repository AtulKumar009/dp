using HIT.BLL.Interfaces.ESI;
using HIT.Common.DTOs.ESI;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.ESI;
using HIT.DAL.Models.ESI;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.ESI
{
    public class EmployeeESIDetailsService :IEmployeeESIDetailsService
    {

        private readonly IEmployeeESIDetailsRepository _employeeESIDetailsRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;


        public EmployeeESIDetailsService(
            IEmployeeESIDetailsRepository employeeESIDetailsRepository,
             ITokenHelper tokenHelper,
            IHttpContextAccessor httpContextAccessor


            )
        {
            _employeeESIDetailsRepository = employeeESIDetailsRepository;

            _tokenHelper = tokenHelper;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<EmployeeESIDetailsResponse> UpdateEmployeeESIDetailsAsync(int employeeESIId, EmployeeESIDetailsRequest request)
        {
            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            var model = new EmployeeESIDetails
            {
                EmployeeESIId = employeeESIId,
                CompanyId = companyId,
                EmployeeId = request.EmployeeId,
                ESINumber = request.ESINumber,
                IsApplicable = request.IsApplicable,
                CoverageStartDate = request.CoverageStartDate,
                CoverageEndDate = request.CoverageEndDate,
                UpdatedBy = userId,
                UpdatedAt = DateTime.Now
            };

            await _employeeESIDetailsRepository.UpdateEmployeeESIDetails(model);

            return new EmployeeESIDetailsResponse
            {
                EmployeeESIId = employeeESIId,
                CompanyId = model.CompanyId,
                EmployeeId = model.EmployeeId,
                ESINumber = model.ESINumber,
                IsApplicable = model.IsApplicable,
                CoverageStartDate = model.CoverageStartDate,
                CoverageEndDate = model.CoverageEndDate,
                CreatedBy = model.CreatedBy,
                CreatedAt = model.CreatedAt
            };
        }
        public async Task<EmployeeESIDetailsResponse?> GetEmployeeESIDetailsByEmployeeIdAsync(int employeeId)
        {
            int companyId = GetCurrentCompanyId();

            var employeeEsi = await _employeeESIDetailsRepository.GetEmployeeESIDetailsByEmployeeIdAsync(employeeId, companyId);
            if (employeeEsi == null) return null;

            return new EmployeeESIDetailsResponse
            {
                EmployeeESIId = employeeEsi.EmployeeESIId,
                CompanyId = employeeEsi.CompanyId,
                EmployeeId = employeeEsi.EmployeeId,
                ESINumber = employeeEsi.ESINumber,
                IsApplicable = employeeEsi.IsApplicable,
                CoverageStartDate = employeeEsi.CoverageStartDate,
                CoverageEndDate = employeeEsi.CoverageEndDate,
                CreatedBy = employeeEsi.CreatedBy,
                CreatedAt = employeeEsi.CreatedAt
            };
        }

        public async Task<List<EmployeeESIDetailsResponse>> GetAllEmployeeESIDetails()
        {
            int companyId = GetCurrentCompanyId();
            try
            {
                var employeeEsiList = await _employeeESIDetailsRepository.GetAllEmployeeESIDetailsAsync(companyId);

                var response = employeeEsiList.Select(e => new EmployeeESIDetailsResponse
                {
                    EmployeeESIId = e.EmployeeESIId,
                    CompanyId = e.CompanyId,
                    EmployeeId = e.EmployeeId,
                    ESINumber = e.ESINumber,
                    IsApplicable = e.IsApplicable,
                    CoverageStartDate = e.CoverageStartDate,
                    CoverageEndDate = e.CoverageEndDate,
                    CreatedBy = e.CreatedBy,
                    CreatedAt = e.CreatedAt
                }).ToList();

                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetAllEmployeeESIDetails] ERROR: {ex.Message}");
                throw;
            }
        }
        public async Task<EmployeeESIDetailsResponse?> GetEmployeeESIDetailsByIdAsync(int employeeESIId)
        {
            int companyId = GetCurrentCompanyId();
            try
            {
                var employeeEsi = await _employeeESIDetailsRepository.GetEmployeeESIDetailsByIdAsync(employeeESIId, companyId);
                if (employeeEsi == null) return null;

                return new EmployeeESIDetailsResponse
                {
                    EmployeeESIId = employeeEsi.EmployeeESIId,
                    CompanyId = employeeEsi.CompanyId,
                    EmployeeId = employeeEsi.EmployeeId,
                    ESINumber = employeeEsi.ESINumber,
                    IsApplicable = employeeEsi.IsApplicable,
                    CoverageStartDate = employeeEsi.CoverageStartDate,
                    CoverageEndDate = employeeEsi.CoverageEndDate,
                    CreatedBy = employeeEsi.CreatedBy,
                    CreatedAt = employeeEsi.CreatedAt
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetEmployeeESIDetailsByIdAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<EmployeeESIDetailsResponse> CreateEmployeeESIDetails(EmployeeESIDetailsRequest request)
        {
            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            try
            {
                var newEmployeeESI = new EmployeeESIDetails
                {
                    CompanyId = companyId,
                    EmployeeId = request.EmployeeId,
                    ESINumber = request.ESINumber,
                    IsApplicable = request.IsApplicable,
                    CoverageStartDate = request.CoverageStartDate,
                    CoverageEndDate = request.CoverageEndDate,
                    CreatedBy = userId,
                    CreatedAt = DateTime.Now
                };

                int id = await _employeeESIDetailsRepository.CreateEmployeeESIDetails(newEmployeeESI);

                return new EmployeeESIDetailsResponse
                {
                    EmployeeESIId = id,
                    CompanyId = newEmployeeESI.CompanyId,
                    EmployeeId = newEmployeeESI.EmployeeId,
                    ESINumber = newEmployeeESI.ESINumber,
                    IsApplicable = newEmployeeESI.IsApplicable,
                    CoverageStartDate = newEmployeeESI.CoverageStartDate,
                    CoverageEndDate = newEmployeeESI.CoverageEndDate,
                    CreatedBy = newEmployeeESI.CreatedBy,
                    CreatedAt = newEmployeeESI.CreatedAt
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Service.CreateEmployeeESIDetails] ERROR: {ex.Message}");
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

        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                throw new UnauthorizedAccessException("User ID not found in token or invalid.");

            return userId;
        }

    }
}
