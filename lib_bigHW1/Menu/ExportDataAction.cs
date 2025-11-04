using System.Collections.Generic;
using lib_bigHW1.Export;
using lib_bigHW1.Repositories;
using lib_bigHW1.Validators;

namespace lib_bigHW1.Menu
{
    public class ExportDataAction : IMenuAction
    {
        private readonly DataExporter _exporter;
        private readonly IBankAccountRepository _bankAccountRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IOperationRepository _operationRepository;
        private readonly PathValidator _pathValidator;

        public ExportDataAction(
            DataExporter exporter,
            IBankAccountRepository bankAccountRepository,
            ICategoryRepository categoryRepository,
            IOperationRepository operationRepository,
            PathValidator pathValidator)
        {
            _exporter = exporter;
            _bankAccountRepository = bankAccountRepository;
            _categoryRepository = categoryRepository;
            _operationRepository = operationRepository;
            _pathValidator = pathValidator;
        }

        public string Name => "Экспортировать данные";

        public void Execute()
        {
            Console.Clear();
            Console.WriteLine("Выберите формат файла для экспорта:");
            Console.WriteLine("1. JSON");
            Console.WriteLine("2. YAML");
            Console.WriteLine("3. CSV");

            bool isChoiceValid = false;

            while (!isChoiceValid)
            {
                Console.Write("Нажмите 1, 2 или 3: ");
                var key = Console.ReadKey(true).Key;

                switch (key)
                {
                    case ConsoleKey.D1:
                        ExportToFile("JSON");
                        isChoiceValid = true;
                        break;
                    case ConsoleKey.D2:
                        ExportToFile("YAML");
                        isChoiceValid = true;
                        break;
                    case ConsoleKey.D3:
                        ExportToFile("CSV");
                        isChoiceValid = true;
                        break;
                    default:
                        Console.WriteLine("Некорректный выбор. Попробуйте снова.");
                        break;
                }
            }
        }

        private void ExportToFile(string format)
        {
            IDataExporterVisitor visitor;
            switch (format.ToLower())
            {
                case "json":
                    visitor = new JsonDataExporterVisitor();
                    break;
                // Добавьте другие форматы при необходимости
                default:
                    throw new NotSupportedException($"Формат {format} не поддерживается");
            }

            var exporter = new DataExporter(visitor);
            var filePath = _pathValidator.GetFilePath($"Введите путь для сохранения файла ({format}): ");
            var data = GetExportData();

            try
            {
                exporter.Export(filePath, data);
                Console.WriteLine($"Данные успешно экспортированы в формате {format}.");
                Thread.Sleep(3000);
            }
            catch (Exception ex)
            {
                ErrorHandler.HandleGeneralException(ex);
            }
        }

        private IEnumerable<object> GetExportData()
        {
            // Получаем все данные из репозиториев
            var accounts = _bankAccountRepository.GetAll();
            var categories = _categoryRepository.GetAll();
            var operations = _operationRepository.GetAll();

            // Объединяем данные в один список
            var allData = new List<object>();
            allData.AddRange(accounts);
            allData.AddRange(categories);
            allData.AddRange(operations);

            return allData;
        }
    }
}