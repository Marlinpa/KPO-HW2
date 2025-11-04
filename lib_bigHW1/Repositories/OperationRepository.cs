using System.Collections.Generic;
using lib_bigHW1.Models;

namespace lib_bigHW1.Repositories
{
    public class OperationRepository : IOperationRepository
    {
        private readonly List<Operation> _operations = new();
        private static int _lastId = 0;

        public void Add(Operation operation)
        {
            operation.Id = ++_lastId;
            _operations.Add(operation);
        }

        public void Update(Operation operation)
        {
            var existingOperation = GetById(operation.Id);
            if (existingOperation != null)
            {
                existingOperation.Amount = operation.Amount;
                existingOperation.Date = operation.Date;
                existingOperation.Description = operation.Description;
                existingOperation.CategoryId = operation.CategoryId;
            }
        }

        public void Delete(int id)
        {
            var operation = GetById(id);
            if (operation != null)
            {
                _operations.Remove(operation);
            }
        }

        public Operation GetById(int id) => _operations.FirstOrDefault(o => o.Id == id);

        public IEnumerable<Operation> GetAll() => _operations;

        public IEnumerable<Operation> GetByBankAccountId(int bankAccountId) =>
            _operations.Where(o => o.BankAccountId == bankAccountId);
    }
}