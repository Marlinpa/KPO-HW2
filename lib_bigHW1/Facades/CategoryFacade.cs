using lib_bigHW1.Models;
using lib_bigHW1.Repositories;

namespace lib_bigHW1.Facades
{
    public class CategoryFacade : ICategoryFacade
    {
        private readonly ICategoryRepository _repository;

        public CategoryFacade(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public void CreateCategory(string type, string name)
        {
            if (type != "Income" && type != "Expense")
                throw new ArgumentException("Тип категории должен быть Income или Expense.");

            var category = new Category { Type = type, Name = name };
            _repository.Add(category);
        }

        public void UpdateCategory(int id, string name)
        {
            var category = _repository.GetById(id);
            if (category == null)
                throw new ArgumentException("Категория не найдена.");

            category.Name = name;
            _repository.Update(category);
        }

        public void DeleteCategory(int id) => _repository.Delete(id);
        public Category GetCategoryById(int id) => _repository.GetById(id);
        public IEnumerable<Category> GetAllCategories() => _repository.GetAll();
    }
}