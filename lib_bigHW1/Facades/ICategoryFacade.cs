using lib_bigHW1.Models;

namespace lib_bigHW1.Facades
{
    public interface ICategoryFacade
    {
        void CreateCategory(string type, string name);
        void UpdateCategory(int id, string name);
        void DeleteCategory(int id);
        Category GetCategoryById(int id);
        IEnumerable<Category> GetAllCategories();
    }
}