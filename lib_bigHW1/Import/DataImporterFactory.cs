using lib_bigHW1.Import;
using lib_bigHW1.Repositories;

namespace lib_bigHW1.Factories
{
    public class DataImporterFactory : IDataImporterFactory
    {
        private readonly IBankAccountRepository _bankAccountRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IOperationRepository _operationRepository;

        public DataImporterFactory(
            IBankAccountRepository bankAccountRepository,
            ICategoryRepository categoryRepository,
            IOperationRepository operationRepository)
        {
            _bankAccountRepository = bankAccountRepository;
            _categoryRepository = categoryRepository;
            _operationRepository = operationRepository;
        }

        public DataImporter<object> CreateImporter(string format)
        {
            return format.ToLower() switch
            {
                "json" => new JsonDataImporter<object>(
                    _bankAccountRepository,
                    _categoryRepository,
                    _operationRepository),
                "yaml" => new YamlDataImporter<object>(
                    _bankAccountRepository,
                    _categoryRepository,
                    _operationRepository),
                "csv" => new CsvDataImporter<object>(
                    _bankAccountRepository,
                    _categoryRepository,
                    _operationRepository),
                _ => throw new NotSupportedException($"Формат {format} не поддерживается")
            };
        }

        public bool IsSupportedFormat(string format)
        {
            return format.ToLower() switch
            {
                "json" => true,
                "yaml" => true,
                "csv" => true,
                _ => false
            };
        }
    }
}