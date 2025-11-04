using System.Collections.Generic;
using lib_bigHW1.Models;

namespace lib_bigHW1.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly List<Category> _categories = new();
        private static int _lastId = 0;

        public void Add(Category category)
        {
            category.Id = ++_lastId;
            _categories.Add(category);
        }

        public void Update(Category category)
        {
            var existingCategory = GetById(category.Id);
            if (existingCategory != null)
            {
                existingCategory.Name = category.Name;
                existingCategory.Type = category.Type;
            }
        }

        public void Delete(int id)
        {
            var category = GetById(id);
            if (category != null)
            {
                _categories.Remove(category);
            }
        }

        public Category GetById(int id) => _categories.FirstOrDefault(c => c.Id == id);

        public IEnumerable<Category> GetAll() => _categories;
    }
}