using lib_bigHW1.Import;

namespace lib_bigHW1.Factories
{
    public interface IDataImporterFactory
    {
        DataImporter<object> CreateImporter(string format);
        bool IsSupportedFormat(string format);
    }
}