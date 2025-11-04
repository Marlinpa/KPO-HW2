using System.Collections.Generic;

namespace lib_bigHW1.Import
{
    public interface IDataParser<T>
    {
        IEnumerable<T> Parse(string filePath);
    }
}