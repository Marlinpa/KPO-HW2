using System.Collections.Generic;
using System.Linq;
using lib_bigHW1.Models;
using lib_bigHW1.Repositories;

namespace lib_bigHW1.Facades
{
    public class AnalyticsFacade : IAnalyticsFacade
    {
        private readonly IOperationRepository _operationRepository;
        private readonly ICategoryRepository _categoryRepository;

        public AnalyticsFacade(IOperationRepository operationRepository, ICategoryRepository categoryRepository)
        {
            _operationRepository = operationRepository;
            _categoryRepository = categoryRepository;
        }

        public double GetIncomeExpenseDifference(DateTime startDate, DateTime endDate)
        {
            var operations = _operationRepository.GetAll()
                .Where(o => o.Date >= startDate && o.Date <= endDate);

            var income = operations.Where(o => o.Type == "Income").Sum(o => o.Amount);
            var expense = operations.Where(o => o.Type == "Expense").Sum(o => o.Amount);

            return income - expense;
        }

        public Dictionary<string, double> GetOperationsGroupedByCategory()
        {
            var operations = _operationRepository.GetAll();
            var categories = _categoryRepository.GetAll();

            return operations
                .GroupBy(o => o.CategoryId)
                .ToDictionary(
                    g => categories.FirstOrDefault(c => c.Id == g.Key)?.Name ?? "Неизвестная категория",
                    g => g.Sum(o => o.Amount)
                );
        }
    }
}