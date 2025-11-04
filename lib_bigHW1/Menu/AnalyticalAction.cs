using System;
using lib_bigHW1.Facades;

namespace lib_bigHW1.Menu
{
    public class AnalyticalAction : IMenuAction
    {
        private readonly IAnalyticsFacade _analyticsFacade;

        public AnalyticalAction(IAnalyticsFacade analyticsFacade)
        {
            _analyticsFacade = analyticsFacade;
        }

        public string Name => "Просмотреть аналитику";

        public void Execute()
        {
            Console.Clear();

            Console.WriteLine("Выберите тип аналитики:");
            Console.WriteLine("1. Разница доходов и расходов за период");
            Console.WriteLine("2. Группировка по категориям");

            bool isChoiceValid = false;

            while (!isChoiceValid)
            {
                Console.Write("Нажмите 1 или 2: ");
                var key = Console.ReadKey(true).Key;

                switch (key)
                {
                    case ConsoleKey.D1:
                        ShowIncomeExpenseDifference();
                        isChoiceValid = true;
                        break;
                    case ConsoleKey.D2:
                        ShowCategoryGrouping();
                        isChoiceValid = true;
                        break;
                    default:
                        Console.WriteLine("Некорректный выбор. Попробуйте снова.");
                        break;
                }
            }

            Console.WriteLine();
            Console.WriteLine("Нажмите любую клавишу для возврата в меню...");
            Console.ReadKey(true);
        }

        private void ShowIncomeExpenseDifference()
        {
            Console.WriteLine();

            DataProcessing.ReadDateTime("Введите начальную дату (гггг-мм-дд): ", out DateTime startDate);
            DataProcessing.ReadDateTime("Введите конечную дату (гггг-мм-дд): ", out DateTime endDate);

            var result = _analyticsFacade.GetIncomeExpenseDifference(startDate, endDate);
            Console.WriteLine($"Разница между доходами и расходами: {result}");
        }

        private void ShowCategoryGrouping()
        {
            var groupedData = _analyticsFacade.GetOperationsGroupedByCategory();
            Console.WriteLine();
            foreach (var group in groupedData)
            {
                Console.WriteLine($"Категория: {group.Key}, Сумма: {group.Value}");
            }
        }
    }
}