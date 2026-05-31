using System;
using FinanceApp.Facades;

namespace FinanceApp.Commands
{
    public class CreateAccountCommand : Command
    {
        private BankAccountFacade bankAccountFacade;
        private string name;
        private double balance;

        public CreateAccountCommand(BankAccountFacade facade, string name, double balance)
        {
            bankAccountFacade = facade;
            this.name = name;
            this.balance = balance;
        }

        public override void Execute()
        {
            var account = bankAccountFacade.CreateAccount(name, balance);
            Console.WriteLine("Создан счет: " + account);
        }
    }
}