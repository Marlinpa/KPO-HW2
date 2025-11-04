using lib_bigHW1.Models;
using lib_bigHW1.Repositories;

namespace lib_bigHW1.Facades
{
    public class OperationFacade : IOperationFacade
    {
        private readonly IOperationRepository _operationRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IBankAccountRepository _bankAccountRepository; // Добавляем зависимость

        public OperationFacade(
            IOperationRepository operationRepository,
            ICategoryRepository categoryRepository,
            IBankAccountRepository bankAccountRepository) // Внедряем BankAccountRepository
        {
            _operationRepository = operationRepository;
            _categoryRepository = categoryRepository;
            _bankAccountRepository = bankAccountRepository;
        }

        public void CreateOperation(int bankAccountId, int categoryId, double amount, string description)
        {
            if (amount < 0)
                throw new ArgumentException("Сумма операции не может быть отрицательной при создании.");

            // Получаем категорию из внедренного репозитория
            var category = _categoryRepository.GetById(categoryId);
            if (category == null)
                throw new ArgumentException("Категория не найдена.");

            // Получаем счет из внедренного репозитория
            var bankAccount = _bankAccountRepository.GetById(bankAccountId);
            if (bankAccount == null)
                throw new ArgumentException("Счет не найден.");

            // Если это расход, делаем сумму отрицательной
            if (category.Type == "Expense")
            {
                amount = -amount;
            }

            var operation = new Operation
            {
                BankAccountId = bankAccountId,
                CategoryId = categoryId,
                Amount = amount,
                Description = description,
                Date = DateTime.Now
            };

            _operationRepository.Add(operation);

            // Обновляем баланс счета
            bankAccount.Balance += amount;
            _bankAccountRepository.Update(bankAccount);
        }

        public void UpdateOperation(int id, int bankAccountId, int categoryId, double amount, string description)
        {
            var operation = _operationRepository.GetById(id);
            if (operation == null)
                throw new ArgumentException("Операция не найдена.");

            operation.BankAccountId = bankAccountId;
            operation.CategoryId = categoryId;
            operation.Amount = amount;
            operation.Description = description;
            _operationRepository.Update(operation);
        }

        public void DeleteOperation(int id) => _operationRepository.Delete(id);
        public Operation GetOperationById(int id) => _operationRepository.GetById(id);
        public IEnumerable<Operation> GetAllOperations() => _operationRepository.GetAll();
    }
}