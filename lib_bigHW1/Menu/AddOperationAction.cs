using lib_bigHW1.Facades;
using lib_bigHW1.Models;

namespace lib_bigHW1.Menu
{
    public class AddOperationAction : IMenuAction
    {
        private readonly IOperationFacade _operationFacade;
        private readonly IBankAccountFacade _bankAccountFacade;
        private readonly ICategoryFacade _categoryFacade;

        public AddOperationAction(
            IOperationFacade operationFacade,
            IBankAccountFacade bankAccountFacade,
            ICategoryFacade categoryFacade)
        {
            _operationFacade = operationFacade;
            _bankAccountFacade = bankAccountFacade;
            _categoryFacade = categoryFacade;
        }

        public string Name => "Добавить операцию";

        public void Execute()
        {
            Console.Clear();
            Console.WriteLine("=== Добавление операции ===");

            var accounts = _bankAccountFacade.GetAllAccounts().ToList();

            if (accounts.Count == 0)
            {
                Console.WriteLine("Нет доступных банковских счетов. Добавьте хотя бы один счет.");
                Console.WriteLine("Нажмите любую клавишу для возврата в главное меню...");
                Console.ReadKey(true);
                return;
            }

            for (int i = 0; i < accounts.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {accounts[i].Name} (ID: {accounts[i].Id})");
            }

            DataProcessing.ReadInt("Введите номер счета: ", out int accountIndex, 1, accounts.Count);
            var selectedAccount = accounts[accountIndex - 1];

            var categories = _categoryFacade.GetAllCategories().ToList();

            if (categories.Count == 0)
            {
                Console.WriteLine("Нет доступных категорий. Добавьте хотя бы одну категорию.");
                Console.WriteLine("Нажмите любую клавишу для возврата в главное меню...");
                Console.ReadKey(true);
                return;
            }

            Console.WriteLine("Выберите категорию:");
            for (int i = 0; i < categories.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {categories[i].Name} (Тип: {categories[i].Type}, ID: {categories[i].Id})");
            }

            DataProcessing.ReadInt("Введите номер категории: ", out int categoryIndex, 1, categories.Count);
            var selectedCategory = categories[categoryIndex - 1];

            DataProcessing.ReadDouble("Введите сумму операции: ", out double amount, min: 0);

            DataProcessing.ReadString("Введите описание (необязательно): ", out string description, allowEmpty: true);

            _operationFacade.CreateOperation(selectedAccount.Id, selectedCategory.Id, amount, description);
            Console.WriteLine("Операция успешно добавлена!");

            Thread.Sleep(3000);
        }
    }
}