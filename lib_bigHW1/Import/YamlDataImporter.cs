using lib_bigHW1.Repositories;
using System.Collections.Generic;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace lib_bigHW1.Import
{
    public class YamlDataImporter<T> : DataImporter<T>
    {
        public YamlDataImporter(
            IBankAccountRepository bankAccountRepository,
            ICategoryRepository categoryRepository,
            IOperationRepository operationRepository)
            : base(new YamlDataParser<T>(), bankAccountRepository, categoryRepository, operationRepository)
        {
        }

        protected override IEnumerable<T> ParseData(string filePath)
        {
            var yaml = System.IO.File.ReadAllText(filePath);
            var deserializer = new DeserializerBuilder()
                .WithNamingConvention(CamelCaseNamingConvention.Instance)
                .Build();
            return deserializer.Deserialize<List<T>>(yaml);
        }
    }
}