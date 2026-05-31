using System;
using FinanceApp.DI;

namespace FinanceApp.Commands
{
    public class DeleteAccountCommand
    {
        private readonly dynamic bankAccountFacade;
        private readonly Guid accountId;

        public DeleteAccountCommand(dynamic bankAccountFacade, Guid accountId)
        {
            this.bankAccountFacade = bankAccountFacade;
            this.accountId = accountId;
        }

        public void Execute()
        {
            try
            {
                bankAccountFacade.DeleteAccount(accountId);
                Console.WriteLine("Счет успешно удален.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка при удалении счета: " + ex.Message);
            }
        }
    }
}