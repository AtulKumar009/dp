using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Policy.Work_Type;
using HIT.DAL.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Policy.Work_Type
{
    public class CategoryRepository : ICategoryMasterRepository
    {
        public async Task<int> CreateCategoryAsync(CategoryMaster category)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@CategoryName", category.CategoryName);
                parameters.Add("@Description", category.Description);
                parameters.Add("@IsActive", category.IsActive);
                parameters.Add("@CreatedBy", category.CreatedBy);
                parameters.Add("@CreatedAt", DateTime.UtcNow);
                parameters.Add("@CompanyId", category.CompanyId);

                var sql = @"
                    INSERT INTO CategoryMaster (CategoryName, Description, IsActive, CreatedBy, CreatedAt, CompanyId)
                    VALUES (@CategoryName, @Description, @IsActive, @CreatedBy, @CreatedAt, @CompanyId);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                return await connection.QuerySingleAsync<int>(sql, parameters);
            }
            catch (Exception ex)
            {
                // Log the exception if you have a logging mechanism
                throw new Exception("Error creating category: " + ex.Message, ex);
            }
        }

        public async Task<IEnumerable<CategoryMaster>> GetAllCategoriesAsync(int companyId)
        {
            try
            {
                Debug.WriteLine("🔍 [DEBUG] Entered GetAllCategoriesAsync()");
                Debug.WriteLine($"🔸 [DEBUG] Incoming companyId: {companyId}");

                using var connection = DbContextHelper.GetConnection();
                Debug.WriteLine("✅ [DEBUG] Database connection created successfully.");

                var sql = "SELECT * FROM CategoryMaster WHERE CompanyId = @CompanyId ORDER BY CreatedAt DESC";
                Debug.WriteLine($"🧠 [DEBUG] SQL Query: {sql}");

                var result = await connection.QueryAsync<CategoryMaster>(sql, new { CompanyId = companyId });
                Debug.WriteLine($"📦 [DEBUG] Query executed. Rows fetched: {result?.Count() ?? 0}");

                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"❌ [DEBUG] Exception caught: {ex.Message}");
                Debug.WriteLine($"❌ [DEBUG] StackTrace: {ex.StackTrace}");
                throw new Exception("Error fetching categories: " + ex.Message, ex);
            }
        }

        public async Task<CategoryMaster?> GetCategoryByIdAsync(int id, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = "SELECT * FROM CategoryMaster WHERE CategoryId = @Id AND CompanyId = @CompanyId";
                return await connection.QueryFirstOrDefaultAsync<CategoryMaster>(sql, new { Id = id, CompanyId = companyId });
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching category by ID: " + ex.Message, ex);
            }
        }

        public async Task<bool> UpdateCategoryAsync(CategoryMaster category)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = @"
                    UPDATE CategoryMaster
                    SET CategoryName = @CategoryName,
                        Description = @Description,
                        IsActive = @IsActive,
                        UpdatedBy = @UpdatedBy,
                        UpdatedAt = @UpdatedAt
                    WHERE CategoryId = @CategoryId AND CompanyId = @CompanyId";

                int rows = await connection.ExecuteAsync(sql, category);
                return rows > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating category: " + ex.Message, ex);
            }
        }
    }
}
