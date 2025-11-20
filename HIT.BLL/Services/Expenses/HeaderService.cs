using HIT.BLL.Interfaces.Expenses;
using HIT.Common.DTOs.Expenses;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Expenses;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace HIT.BLL.Services.Expenses
{
    public class HeaderService : IHeaderService
    {
        private readonly IHeadersRepository headersRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public HeaderService(
            IHeadersRepository headersRepository,
            ITokenHelper tokenHelper,
            IHttpContextAccessor httpContextAccessor)
        {
            this.headersRepository = headersRepository;
            _tokenHelper = tokenHelper;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<IEnumerable<HeaderEmployee>> GetHeadersByEmployeeIdAsync(int employeeId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var employeeHeaders = await headersRepository.GetHeadersByEmployeeIdAsync(companyId, employeeId);
                if (employeeHeaders == null || !employeeHeaders.Any())
                    return Enumerable.Empty<HeaderEmployee>();

                return employeeHeaders.Select(h => new HeaderEmployee
                {
                    HeaderId = h.HeaderId,
                    HeaderName = h.HeaderName,
                    MaxAllowedAmount = h.MaxAllowedAmount,
                    // Add more fields if required
                });
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving Headers with EmployeeId: {employeeId} {ex.Message}", ex);
            }
        }
        public async Task<HeadersResponse?> GetHeaderByIdAsync(int headerId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var header = await headersRepository.GetHeaderByIdAsync(headerId, companyId);
                if (header == null) return null;

                return new HeadersResponse
                {
                    HeaderId = header.HeaderId,
                    HeaderName = header.HeaderName,
                    MaxAllowedAmount = header.MaxAllowedAmount,
                    AllowedToUserIds = header.AllowedToUserIds, // <=== Changed
                    CompanyId = header.CompanyId,
                    Description = header.Description,
                    CreatedAt = header.CreatedAt,
                    CreatedBy = header.CreatedBy
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving Header with ID {headerId}: {ex.Message}", ex);
            }
        }

        public async Task<IEnumerable<HeadersResponse>> GetAllHeadersAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var headers = await headersRepository.GetAllHeadersAsync(companyId);

                return headers.Select(x => new HeadersResponse
                {
                    HeaderId = x.HeaderId,
                    HeaderName = x.HeaderName,
                    MaxAllowedAmount = x.MaxAllowedAmount,
                    AllowedToUserIds = x.AllowedToUserIds, // <=== Changed
                    Description = x.Description,
                    CompanyId = x.CompanyId,
                    CreatedAt = x.CreatedAt,
                    CreatedBy = x.CreatedBy
                }).ToList();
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

        public async Task<HeadersResponse> CreateHeaderAsync(HeadersRequest headersRequest)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();

                if (string.IsNullOrWhiteSpace(headersRequest.HeaderName))
                    throw new ArgumentException("Header name cannot be empty.");

                var header = new DAL.Models.Expenses.Headers
                {
                    HeaderName = headersRequest.HeaderName,
                    Description = headersRequest.Description,
                    CompanyId = companyId,
                    MaxAllowedAmount = headersRequest.MaxAllowedAmount,
                    CreatedBy = userId,
                    CreatedAt = DateTime.Now
                };

                int headerId = await headersRepository.CreateHeaderAsync(header, headersRequest.AllowedToUserIds); // <=== Changed

                return new HeadersResponse
                {
                    HeaderId = headerId,
                    HeaderName = header.HeaderName,
                    Description = header.Description,
                    CompanyId = header.CompanyId,
                    AllowedToUserIds = headersRequest.AllowedToUserIds, // <=== Changed
                    MaxAllowedAmount = header.MaxAllowedAmount,
                    CreatedAt = header.CreatedAt,
                    CreatedBy = userId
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

        // Add an update method to support editing the allowed user IDs:
        public async Task UpdateHeaderAsync(int headerId, HeadersRequest headersRequest)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                var header = new DAL.Models.Expenses.Headers
                {
                    HeaderId = headerId,
                    HeaderName = headersRequest.HeaderName,
                    Description = headersRequest.Description,
                    CompanyId = companyId,
                    MaxAllowedAmount = headersRequest.MaxAllowedAmount
                };

                await headersRepository.UpdateHeaderAsync(header, headersRequest.AllowedToUserIds);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UpdateHeaderAsync] Service error for HeaderId={headerId}: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine("[InnerException] " + ex.InnerException.Message);
                }
                throw new Exception($"Failed to update header (HeaderId={headerId}): {ex.Message}", ex);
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
