using System.Collections.Generic;
using lib_bigHW1.Models;

namespace lib_bigHW1.Repositories
{
    public interface ICategoryRepository
    {
        void Add(Category category);
        void Update(Category category);
        void Delete(int id);
        Category GetById(int id);
        IEnumerable<Category> GetAll();
    }
}