using lib_bigHW1.Models;

namespace lib_bigHW1.Facades
{
    public interface IBankAccountFacade
    {
        void CreateAccount(string name, double initialBalance);
        void UpdateAccount(int id, string name, double balance);
        void DeleteAccount(int id);
        BankAccount GetAccountById(int id);
        IEnumerable<BankAccount> GetAllAccounts();
    }
}