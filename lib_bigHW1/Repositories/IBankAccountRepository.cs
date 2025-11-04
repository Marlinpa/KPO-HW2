using lib_bigHW1.Models;

namespace lib_bigHW1.Repositories
{
    public interface IBankAccountRepository
    {
        void Add(BankAccount account);
        void Update(BankAccount account);
        void Delete(int id);
        BankAccount GetById(int id);
        IEnumerable<BankAccount> GetAll();
    }
}