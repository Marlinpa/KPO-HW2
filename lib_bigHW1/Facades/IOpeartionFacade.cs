using lib_bigHW1.Models;

namespace lib_bigHW1.Facades
{
    public interface IOperationFacade
    {
        void CreateOperation(int bankAccountId, int categoryId, double amount, string description);
        void UpdateOperation(int id, int bankAccountId, int categoryId, double amount, string description);
        void DeleteOperation(int id);
        Operation GetOperationById(int id);
        IEnumerable<Operation> GetAllOperations();
    }
}