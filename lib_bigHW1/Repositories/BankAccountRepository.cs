using System.Collections.Generic;
using lib_bigHW1.Models;

namespace lib_bigHW1.Repositories
{
    public class BankAccountRepository : IBankAccountRepository
    {
        private readonly List<BankAccount> _accounts = new();
        private static int _lastId = 0;

        public void Add(BankAccount account)
        {
            account.Id = ++_lastId;
            _accounts.Add(account);
        }

        public void Update(BankAccount account)
        {
            var existingAccount = GetById(account.Id);
            if (existingAccount != null)
            {
                existingAccount.Name = account.Name;
                existingAccount.Balance = account.Balance;
            }
        }

        public void Delete(int id)
        {
            var account = GetById(id);
            if (account != null)
            {
                _accounts.Remove(account);
            }
        }

        public BankAccount GetById(int id) => _accounts.FirstOrDefault(a => a.Id == id);

        public IEnumerable<BankAccount> GetAll() => _accounts;
    }
}