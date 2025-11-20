using HIT.BLL.Interfaces.Policy.Work_Type;
using HIT.Common.DTOs.Policy.Work_Type;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace HIT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _service;

        public CategoryController(ICategoryService service)
        {
            _service = service;
            Debug.WriteLine("🧩 [DEBUG] CategoryController initialized.");
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CategoryMasterRequest dto)
        {
            Debug.WriteLine("🚀 [DEBUG] POST /api/category/create called");
            Debug.WriteLine($"🧠 [DEBUG] Payload: Name={dto?.CategoryName}, Desc={dto?.Description}, Active={dto?.IsActive}");

            try
            {
                var response = await _service.CreateCategoryAsync(dto);
                Debug.WriteLine($"✅ [DEBUG] Category created with ID: {response.CategoryId}");
                return Ok(new { message = "Category created successfully", data = response });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"❌ [DEBUG] CreateCategoryAsync failed: {ex.Message}");
                Debug.WriteLine(ex.StackTrace);
                return StatusCode(500, new { message = "Error creating category", error = ex.Message });
            }
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            Debug.WriteLine("🚀 [DEBUG] GET /api/category/all called");

            try
            {
                var list = await _service.GetAllCategoriesAsync();
                var count = list?.Count() ?? 0;
                Debug.WriteLine($"✅ [DEBUG] {count} categories fetched successfully.");
                return Ok(new { message = "Fetched all categories", data = list });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"❌ [DEBUG] GetAllCategoriesAsync failed: {ex.Message}");
                Debug.WriteLine(ex.StackTrace);
                return StatusCode(500, new { message = "Error fetching categories", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            Debug.WriteLine($"🚀 [DEBUG] GET /api/category/{id} called");

            try
            {
                var category = await _service.GetCategoryByIdAsync(id);
                if (category == null)
                {
                    Debug.WriteLine($"⚠️ [DEBUG] No category found with ID {id}");
                    return NotFound(new { message = "Category not found" });
                }

                Debug.WriteLine($"✅ [DEBUG] Category fetched successfully: {category.CategoryName}");
                return Ok(new { message = "Fetched category", data = category });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"❌ [DEBUG] GetCategoryByIdAsync failed: {ex.Message}");
                Debug.WriteLine(ex.StackTrace);
                return StatusCode(500, new { message = "Error fetching category by ID", error = ex.Message });
            }
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CategoryMasterRequest dto)
        {
            Debug.WriteLine($"🚀 [DEBUG] PUT /api/category/update/{id} called");
            Debug.WriteLine($"🧠 [DEBUG] Payload: Name={dto?.CategoryName}, Desc={dto?.Description}, Active={dto?.IsActive}");

            try
            {
                var updated = await _service.UpdateCategoryAsync(id, dto);

                if (!updated)
                {
                    Debug.WriteLine($"⚠️ [DEBUG] Update failed for category ID {id}");
                    return NotFound(new { message = "Update failed or category not found" });
                }

                Debug.WriteLine($"✅ [DEBUG] Category {id} updated successfully.");
                return Ok(new { message = "Category updated successfully" });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"❌ [DEBUG] UpdateCategoryAsync failed: {ex.Message}");
                Debug.WriteLine(ex.StackTrace);
                return StatusCode(500, new { message = "Error updating category", error = ex.Message });
            }
        }
    }
}
