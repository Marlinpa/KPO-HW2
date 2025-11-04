using System;
using lib_bigHW1.Facades;

namespace lib_bigHW1.Menu
{
    public class ViewBankAccountsAction : IMenuAction
    {
        private readonly IBankAccountFacade _bankAccountFacade;

        public ViewBankAccountsAction(IBankAccountFacade bankAccountFacade)
        {
            _bankAccountFacade = bankAccountFacade;
        }

        public string Name => "Просмотреть все банковские счета";

        public void Execute()
        {
            Console.Clear();

            var accounts = _bankAccountFacade.GetAllAccounts().ToList();

            Console.WriteLine("=== Список банковских счетов ===");
            if (accounts.Count == 0)
            {
                Console.WriteLine("Нет доступных банковских счетов.");
            }else
            {
                foreach (var account in accounts)
                {
                    Console.WriteLine($"ID: {account.Id}, Название: {account.Name}, Баланс: {account.Balance}");
                }
            }
            

            Console.WriteLine();
            Console.WriteLine("Нажмите любую клавишу для возврата в меню...");
            Console.ReadKey(true);
        }
    }
}