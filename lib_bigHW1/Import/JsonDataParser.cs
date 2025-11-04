using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace lib_bigHW1.Import
{
    public class JsonDataParser<T> : IDataParser<T>
    {
        public IEnumerable<T> Parse(string filePath)
        {
            var json = File.ReadAllText(filePath);

            try
            {
                // Пытаемся десериализовать как список объектов
                return JsonSerializer.Deserialize<List<T>>(json);
            }
            catch (JsonException)
            {
                // Если это не список, пытаемся десериализовать как один объект
                var singleObject = JsonSerializer.Deserialize<T>(json);
                return new List<T> { singleObject };
            }
        }
    }
}