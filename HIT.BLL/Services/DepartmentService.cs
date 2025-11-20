using HIT.BLL.Interfaces;
using HIT.Common.DTOs.Department;
using HIT.Common.Helpers;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces;
using HIT.DAL.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _repo;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public DepartmentService(IDepartmentRepository repo, IHttpContextAccessor httpContextAccessor, ITokenHelper tokenHelper)
        {
            _repo = repo;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
        }
        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                throw new UnauthorizedAccessException("User ID not found in token or invalid.");

            return userId;
        }
        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company context missing");
            return companyId.Value;
        }

        public async Task<int> CreateAsync(DepartmentRequest request)
        {
            var companyId = GetCurrentCompanyId();
            int userid= GetCurrentUserId();
            var dept = new Department
            {
                Name = request.Name,
                Description = request.Description,
                AdminUserId = userid
            };
            return await _repo.CreateAsync(dept, companyId);
        }

        public async Task<bool> UpdateAsync(int id, DepartmentRequest request)
        {
            var companyId = GetCurrentCompanyId();
            var dept = new Department
            {
                Name = request.Name,
                Description = request.Description
            };
            return await _repo.UpdateAsync(id, dept, companyId);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var companyId = GetCurrentCompanyId();
            return await _repo.DeleteAsync(id, companyId);
        }

        public async Task<DepartmentResponse?> GetByIdAsync(int id)
        {
            var companyId = GetCurrentCompanyId();
            var dept = await _repo.GetByIdAsync(id, companyId);
            return dept == null ? null : new DepartmentResponse
            {
                Id = dept.Id,
                Name = dept.Name,
                Description = dept.Description,
                AdminUserId = dept.AdminUserId
            };
        }

        public async Task<List<DepartmentResponse>> GetAllAsync()
        {
            var companyId = GetCurrentCompanyId();
            var list = await _repo.GetAllAsync(companyId);
            return list.Select(d => new DepartmentResponse
            {
                Id = d.Id,
                Name = d.Name,
                Description = d.Description,
                AdminUserId = d.AdminUserId
            }).ToList();
        }
        public async Task<List<int>> CreateBulkAsync(List<DepartmentRequest> requests)
        {
            var ids = new List<int>();
            foreach (var req in requests)
            {
                ids.Add(await CreateAsync(req));
            }
            return ids;
        }
        public async Task BulkInsertAsync(List<DepartmentRequest> departmentRequests)
        {
            int userId = GetCurrentUserId();
            var companyId = GetCurrentCompanyId();
            var departments = departmentRequests.Select(d => new Department
            {
                Name = d.Name,
                Description = d.Description,
                AdminUserId = userId
            }).ToList();

            await _repo.BulkInsertAsync(departments, companyId);
        }

        public async Task<byte[]> ExportToExcelBytesAsync(List<DepartmentResponse> departments)
        {
            return await Task.FromResult(ExcelHelper.ExportToExcel(departments, "Departments"));
        }
    }
}
