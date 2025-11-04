using lib_bigHW1.Models;
using lib_bigHW1.Repositories;

namespace lib_bigHW1.Facades
{
    public class BankAccountFacade : IBankAccountFacade
    {
        private readonly IBankAccountRepository _repository;

        public BankAccountFacade(IBankAccountRepository repository)
        {
            _repository = repository;
        }

        public void CreateAccount(string name, double initialBalance)
        {
            if (initialBalance < 0)
                throw new System.ArgumentException("Initial balance cannot be negative.");

            _repository.Add(new BankAccount { Name = name, Balance = initialBalance });
        }

        public void UpdateAccount(int id, string name, double balance)
        {
            var account = _repository.GetById(id);
            if (account == null)
                throw new System.ArgumentException("Account not found.");

            account.Name = name;
            account.Balance = balance;
        }

        public void UpdateBalance(int bankAccountId, double amount)
        {
            var account = _repository.GetById(bankAccountId);
            if (account == null)
                throw new ArgumentException("Счет не найден.");

            account.Balance += amount;
            UpdateAccount(account.Id, account.Name, account.Balance);
        }

        public void DeleteAccount(int id) => _repository.Delete(id);
        public BankAccount GetAccountById(int id) => _repository.GetById(id);
        public IEnumerable<BankAccount> GetAllAccounts() => _repository.GetAll();
    }
}