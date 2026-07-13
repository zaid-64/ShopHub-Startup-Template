using myshop.Entities.Models;
using System.Collections.Generic;

namespace myshop.BLL.Services.IServices
{
    public interface ICategoryService
    {
        IEnumerable<Category> GetAllCategories();
        Category GetCategoryById(int? id);
        void CreateCategory(Category category);
        void UpdateCategory(Category category);
        void DeleteCategory(int? id);
    }
}