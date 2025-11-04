using lib_bigHW1.Models;
using System.Collections.Generic;
using System.IO;

namespace lib_bigHW1.Export
{
    public class DataExporter
    {
        private readonly IDataExporterVisitor _visitor;

        public DataExporter(IDataExporterVisitor visitor)
        {
            _visitor = visitor;
        }

        public void Export(string filePath, IEnumerable<object> data)
        {
            using var writer = new StreamWriter(filePath);
            foreach (var item in data)
            {
                switch (item)
                {
                    case BankAccount account:
                        _visitor.ExportBankAccount(account, writer);
                        break;
                    case Category category:
                        _visitor.ExportCategory(category, writer);
                        break;
                    case Operation operation:
                        _visitor.ExportOperation(operation, writer);
                        break;
                }
            }
        }
    }
}