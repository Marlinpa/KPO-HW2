using lib_bigHW1.Models;
using System.IO;
using System.Text.Json;

namespace lib_bigHW1.Export
{
    public class JsonDataExporterVisitor : IDataExporterVisitor
    {
        public void ExportBankAccount(BankAccount account, StreamWriter writer)
        {
            var json = JsonSerializer.Serialize(account);
            writer.WriteLine(json);
        }

        public void ExportCategory(Category category, StreamWriter writer)
        {
            var json = JsonSerializer.Serialize(category);
            writer.WriteLine(json);
        }

        public void ExportOperation(Operation operation, StreamWriter writer)
        {
            var json = JsonSerializer.Serialize(operation);
            writer.WriteLine(json);
        }
    }
}