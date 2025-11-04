using lib_bigHW1.Repositories;
using System.Collections.Generic;

namespace lib_bigHW1.Import
{
    public class CsvDataImporter<T> : DataImporter<T>
    {
        public CsvDataImporter(
            IBankAccountRepository bankAccountRepository,
            ICategoryRepository categoryRepository,
            IOperationRepository operationRepository)
            : base(new CsvDataParser<T>(), bankAccountRepository, categoryRepository, operationRepository)
        {
        }

        protected override IEnumerable<T> ParseData(string filePath)
        {
            return _parser.Parse(filePath);
        }
    }
}