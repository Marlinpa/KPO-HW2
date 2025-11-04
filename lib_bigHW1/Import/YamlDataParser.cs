using System.Collections.Generic;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace lib_bigHW1.Import
{
    public class YamlDataParser<T> : IDataParser<T>
    {
        public IEnumerable<T> Parse(string filePath)
        {
            var yaml = File.ReadAllText(filePath);
            var deserializer = new DeserializerBuilder()
                .WithNamingConvention(CamelCaseNamingConvention.Instance)
                .Build();
            return deserializer.Deserialize<List<T>>(yaml);
        }
    }
}