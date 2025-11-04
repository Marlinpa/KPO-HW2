using System.Collections.Generic;
using lib_bigHW1.Models;

namespace lib_bigHW1.Repositories
{
    public interface IOperationRepository
    {
        void Add(Operation operation);
        void Update(Operation operation);
        void Delete(int id);
        Operation GetById(int id);
        IEnumerable<Operation> GetAll();
        IEnumerable<Operation> GetByBankAccountId(int bankAccountId);
    }
}