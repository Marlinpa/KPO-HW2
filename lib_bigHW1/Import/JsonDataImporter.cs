using lib_bigHW1.Repositories;
using System.Collections.Generic;

namespace lib_bigHW1.Import
{
    public class JsonDataImporter<T> : DataImporter<T>
    {
        public JsonDataImporter(
            IBankAccountRepository bankAccountRepository,
            ICategoryRepository categoryRepository,
            IOperationRepository operationRepository)
            : base(new JsonDataParser<T>(), bankAccountRepository, categoryRepository, operationRepository)
        {
        }

        protected override IEnumerable<T> ParseData(string filePath)
        {
            return _parser.Parse(filePath);
        }
    }
}