using lib_bigHW1.Models;
using lib_bigHW1.Repositories;
using System;
using System.Collections.Generic;

namespace lib_bigHW1.Import
{
    public abstract class DataImporter<T>
    {
        protected readonly IDataParser<T> _parser; // Поле для хранения парсера
        protected readonly IBankAccountRepository _bankAccountRepository;
        protected readonly ICategoryRepository _categoryRepository;
        protected readonly IOperationRepository _operationRepository;

        protected DataImporter(
            IDataParser<T> parser,
            IBankAccountRepository bankAccountRepository,
            ICategoryRepository categoryRepository,
            IOperationRepository operationRepository)
        {
            _parser = parser; // Инициализация парсера
            _bankAccountRepository = bankAccountRepository;
            _categoryRepository = categoryRepository;
            _operationRepository = operationRepository;
        }

        public void Import(string filePath, string[] allowedFormats)
        {
            if (!System.IO.File.Exists(filePath))
            {
                Console.WriteLine("Файл не найден.");
                return;
            }

            try
            {
                ValidateFileFormat(filePath, allowedFormats);
                var data = ParseData(filePath);
                ProcessData(data);
                Console.WriteLine("Данные успешно импортированы.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при импорте данных: {ex.Message}");
            }
        }

        private void ValidateFileFormat(string filePath, string[] allowedFormats)
        {
            var extension = System.IO.Path.GetExtension(filePath)?.TrimStart('.');
            if (string.IsNullOrEmpty(extension) || !Array.Exists(allowedFormats, format => format.Equals(extension, StringComparison.OrdinalIgnoreCase)))
            {
                throw new ArgumentException($"Недопустимый формат файла. Допустимые форматы: {string.Join(", ", allowedFormats)}.");
            }
        }

        protected abstract IEnumerable<T> ParseData(string filePath);

        protected virtual void ProcessData(IEnumerable<T> data)
        {
            foreach (var item in data)
            {
                switch (item)
                {
                    case BankAccount account:
                        _bankAccountRepository.Add(account);
                        break;
                    case Category category:
                        _categoryRepository.Add(category);
                        break;
                    case Operation operation:
                        _operationRepository.Add(operation);
                        break;
                    default:
                        Console.WriteLine($"Неизвестный тип данных: {item.GetType().Name}");
                        break;
                }
            }
        }
    }
}