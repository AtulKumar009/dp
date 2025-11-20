using HIT.Common.DTOs.Policy.Work_Type;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Policy.Work_Type
{
    public interface ICategoryService
    { 
        Task<CategoryMasterResponse> CreateCategoryAsync(CategoryMasterRequest dto);
        Task<IEnumerable<CategoryMasterResponse>> GetAllCategoriesAsync();
        Task<CategoryMasterResponse?> GetCategoryByIdAsync(int id);
        Task<bool> UpdateCategoryAsync(int id, CategoryMasterRequest dto);
    }
}
