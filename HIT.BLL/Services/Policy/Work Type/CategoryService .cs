using HIT.BLL.Interfaces.Policy.Work_Type;
using HIT.Common.DTOs.Policy.Work_Type;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Policy.Work_Type;
using HIT.DAL.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Policy.Work_Type
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryMasterRepository _repository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public CategoryService(
            ICategoryMasterRepository repository,
            ITokenHelper tokenHelper,
            IHttpContextAccessor httpContextAccessor
        )
        {
            _repository = repository;
            _tokenHelper = tokenHelper;
            _httpContextAccessor = httpContextAccessor;

            Debug.WriteLine("🧩 [DEBUG] CategoryService initialized successfully.");
        }

        private int GetCurrentCompanyId()
        {
            Debug.WriteLine("🧠 [DEBUG] Fetching current company ID from token...");
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);

            if (!companyId.HasValue)
            {
                Debug.WriteLine("❌ [DEBUG] Company ID missing from token/context!");
                Debugger.Break();
                throw new UnauthorizedAccessException("Company context missing");
            }

            Debug.WriteLine($"✅ [DEBUG] Company ID fetched: {companyId.Value}");
            return companyId.Value;
        }

        private int GetCurrentUserId()
        {
            Debug.WriteLine("🧠 [DEBUG] Fetching current user ID from claims...");
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                Debug.WriteLine("❌ [DEBUG] Invalid or missing user ID claim!");
                Debugger.Break();
                throw new UnauthorizedAccessException("User ID not found in token or invalid.");
            }

            Debug.WriteLine($"✅ [DEBUG] User ID fetched: {userId}");
            return userId;
        }

        public async Task<CategoryMasterResponse> CreateCategoryAsync(CategoryMasterRequest dto)
        {
            Debug.WriteLine("🚀 [DEBUG] Starting CreateCategoryAsync()...");
            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            Debug.WriteLine($"🧾 [DEBUG] Creating category for CompanyId={companyId}, UserId={userId}");
            Debug.WriteLine($"🧠 [DEBUG] Payload: Name={dto.CategoryName}, Desc={dto.Description}, Active={dto.IsActive}");

            var category = new CategoryMaster
            {
                CategoryName = dto.CategoryName,
                Description = dto.Description,
                IsActive = dto.IsActive,
                CreatedBy = userId,
                CompanyId = companyId,
                CreatedAt = DateTime.UtcNow
            };

            var newId = await _repository.CreateCategoryAsync(category);
            Debug.WriteLine($"✅ [DEBUG] Category created successfully with ID: {newId}");

            return new CategoryMasterResponse
            {
                CategoryId = newId,
                CategoryName = category.CategoryName,
                Description = category.Description,
                IsActive = category.IsActive,
                CreatedBy = category.CreatedBy,
                CompanyId = category.CompanyId,
                CreatedAt = category.CreatedAt,

            };
        }

        public async Task<IEnumerable<CategoryMasterResponse>> GetAllCategoriesAsync()
        {
            Debug.WriteLine("🚀 [DEBUG] Starting GetAllCategoriesAsync()...");

            try
            {
                int companyId = GetCurrentCompanyId();
                Debug.WriteLine($"📡 [DEBUG] Fetching categories for CompanyId={companyId}");

                var list = await _repository.GetAllCategoriesAsync(companyId);

                Debug.WriteLine($"✅ [DEBUG] Categories fetched: {list.Count()} rows");

                return list.Select(c => new CategoryMasterResponse
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    Description = c.Description,
                    IsActive = c.IsActive,
                    CreatedBy = c.CreatedBy,
                    CreatedAt = c.CreatedAt,
                    UpdatedBy = c.UpdatedBy,
                    UpdatedAt = c.UpdatedAt,
                    CompanyId=c.CompanyId
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"❌ [DEBUG] Error fetching categories: {ex.Message}");
                Debug.WriteLine(ex.StackTrace);
                Debugger.Break();
                throw new Exception("Error fetching all categories: " + ex.Message, ex);
            }
        }

        public async Task<CategoryMasterResponse?> GetCategoryByIdAsync(int id)
        {
            Debug.WriteLine($"🚀 [DEBUG] Starting GetCategoryByIdAsync({id})...");

            int companyId = GetCurrentCompanyId();
            Debug.WriteLine($"📡 [DEBUG] CompanyId={companyId}, CategoryId={id}");

            var c = await _repository.GetCategoryByIdAsync(id, companyId);

            if (c == null)
            {
                Debug.WriteLine("⚠️ [DEBUG] No category found with given ID.");
                return null;
            }

            Debug.WriteLine($"✅ [DEBUG] Category found: {c.CategoryName}");

            return new CategoryMasterResponse
            {
                CategoryId = c.CategoryId,
                CategoryName = c.CategoryName,
                Description = c.Description,
                IsActive = c.IsActive,
                CreatedBy = c.CreatedBy,
                CreatedAt = c.CreatedAt,
                UpdatedBy = c.UpdatedBy,
                UpdatedAt = c.UpdatedAt
            };
        }

        public async Task<bool> UpdateCategoryAsync(int id, CategoryMasterRequest dto)
        {
            Debug.WriteLine($"🚀 [DEBUG] Starting UpdateCategoryAsync({id})...");
            int userId = GetCurrentUserId();

            var category = new CategoryMaster
            {
                CategoryId = id,
                CategoryName = dto.CategoryName,
                Description = dto.Description,
                IsActive = dto.IsActive,
                UpdatedBy = userId,
                UpdatedAt = DateTime.UtcNow
            };

            Debug.WriteLine($"🧠 [DEBUG] Update payload: {dto.CategoryName}, {dto.Description}, Active={dto.IsActive}");
            Debug.WriteLine($"👤 [DEBUG] UpdatedBy={userId}");

            var success = await _repository.UpdateCategoryAsync(category);

            Debug.WriteLine(success
                ? $"✅ [DEBUG] Category {id} updated successfully."
                : $"❌ [DEBUG] Failed to update category {id}.");

            return success;
        }
    }
}
