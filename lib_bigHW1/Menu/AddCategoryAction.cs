using lib_bigHW1.Facades;

namespace lib_bigHW1.Menu
{
    public class AddCategoryAction : IMenuAction
    {
        private readonly ICategoryFacade _facade;

        public AddCategoryAction(ICategoryFacade facade)
        {
            _facade = facade;
        }

        public string Name => "Добавить категорию";

        public void Execute()
        {
            Console.Clear();
            Console.WriteLine("=== Добавление категории ===");

            string type = null;

            Console.WriteLine("Выберите тип категории:");
            Console.WriteLine("1. Income (Доход)");
            Console.WriteLine("2. Expense (Расход)");

            while (type == null)
            {
                Console.Write("Нажмите 1 или 2: ");
                var key = Console.ReadKey(true).Key;

                switch (key)
                {
                    case ConsoleKey.D1:
                        type = "Income";
                        break;
                    case ConsoleKey.D2:
                        type = "Expense";
                        break;
                    default:
                        Console.WriteLine("Некорректный выбор. Попробуйте снова.");
                        break;
                }
            }

            Console.WriteLine();
            Console.WriteLine($"Выбран тип категории: {type}");

            DataProcessing.ReadString("Введите название категории: ", out var name);

            _facade.CreateCategory(type, name);
            Console.WriteLine("Категория успешно добавлена!");

            Thread.Sleep(3000);
        }
    }
}