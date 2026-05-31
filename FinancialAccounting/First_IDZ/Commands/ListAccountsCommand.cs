using System;
using FinanceApp.Facades;

namespace FinanceApp.Commands
{
    public class ListAccountsCommand : Command
    {
        private BankAccountFacade bankAccountFacade;

        public ListAccountsCommand(BankAccountFacade facade)
        {
            bankAccountFacade = facade;
        }

        public override void Execute()
        {
            var accounts = bankAccountFacade.ListAccounts();
            foreach (var acc in accounts)
                Console.WriteLine(acc);
        }
    }
}