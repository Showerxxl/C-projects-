using System;
using FinanceApp.DI;

namespace FinanceApp.Commands
{
    public class EditAccountCommand
    {
        private readonly dynamic bankAccountFacade;
        private readonly Guid accountId;
        private readonly string newName;
        private readonly double newBalance;

        public EditAccountCommand(dynamic bankAccountFacade, Guid accountId, string newName, double newBalance)
        {
            this.bankAccountFacade = bankAccountFacade;
            this.accountId = accountId;
            this.newName = newName;
            this.newBalance = newBalance;
        }

        public void Execute()
        {
            try
            {
                bankAccountFacade.UpdateAccount(accountId, newName, newBalance);
                Console.WriteLine("Счет успешно отредактирован.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка при редактировании счета: " + ex.Message);
            }
        }
    }
}