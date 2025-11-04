using System;
using lib_bigHW1.Factories;
using lib_bigHW1.Import;
using lib_bigHW1.Validators;

namespace lib_bigHW1.Menu
{
    public class ImportDataAction : IMenuAction
    {
        private readonly IDataImporterFactory _importerFactory;
        private readonly PathValidator _pathValidator;

        public ImportDataAction(
            IDataImporterFactory importerFactory,
            PathValidator pathValidator)
        {
            _importerFactory = importerFactory;
            _pathValidator = pathValidator;
        }

        public string Name => "Импортировать данные";

        public void Execute()
        {
            Console.Clear();
            Console.WriteLine("Выберите формат файла для импорта:");
            Console.WriteLine("1. JSON");
            Console.WriteLine("2. YAML");
            Console.WriteLine("3. CSV");

            string[] formats = { "json", "yaml", "csv" };
            string selectedFormat = null;

            while (selectedFormat == null)
            {
                Console.Write("Нажмите клавишу 1, 2 или 3: ");
                var key = Console.ReadKey(intercept: true).Key;

                switch (key)
                {
                    case ConsoleKey.D1:
                        selectedFormat = formats[0];
                        break;
                    case ConsoleKey.D2: 
                        selectedFormat = formats[1]; 
                        break;
                    case ConsoleKey.D3: 
                        selectedFormat = formats[2];
                        break;
                    default:
                        Console.WriteLine("Некорректный выбор. Пожалуйста, нажмите 1, 2 или 3.");
                        break;
                }
            }

            Console.WriteLine($"{Environment.NewLine}Выбран формат: {selectedFormat}");

            if (!_importerFactory.IsSupportedFormat(selectedFormat))
            {
                Console.WriteLine("Выбранный формат не поддерживается.");
                Thread.Sleep(3000);
                return;
            }

            try
            {
                var importer = _importerFactory.CreateImporter(selectedFormat);
                ImportFromFile(importer, new[] { selectedFormat });
            }
            catch (Exception ex)
            {
                ErrorHandler.HandleGeneralException(ex);
            }

            Thread.Sleep(3000);
        }

        private void ImportFromFile(DataImporter<object> importer, string[] allowedFormats)
        {
            var filePath = _pathValidator.GetFilePath($"Введите путь к файлу ({string.Join(", ", allowedFormats)}): ");
            importer.Import(filePath, allowedFormats);
        }
    }
}