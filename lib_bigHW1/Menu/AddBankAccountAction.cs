using lib_bigHW1.Facades;

namespace lib_bigHW1.Menu
{
    public class AddBankAccountAction : IMenuAction
    {
        private readonly IBankAccountFacade _facade;

        public AddBankAccountAction(IBankAccountFacade facade)
        {
            _facade = facade;
        }

        public string Name => "Добавить банковский счет";

        public void Execute()
        {
            Console.Clear();
            Console.WriteLine("=== Добавление банковского счета ===");

            DataProcessing.ReadString("Введите название счета: ", out var name);

            DataProcessing.ReadDouble("Введите начальный баланс: ", out double balance, 0);

            _facade.CreateAccount(name, balance);
            Console.WriteLine("Счет успешно добавлен!");

            Thread.Sleep(3000);
        }
    }
}