using lib_bigHW1.Models;
using System.IO;

namespace lib_bigHW1.Export
{
    public interface IDataExporterVisitor
    {
        void ExportBankAccount(BankAccount account, StreamWriter writer);
        void ExportCategory(Category category, StreamWriter writer);
        void ExportOperation(Operation operation, StreamWriter writer);
    }
}