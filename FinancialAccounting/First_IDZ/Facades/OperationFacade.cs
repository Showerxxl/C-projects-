using System;
using System.Collections.Generic;
using FinanceApp.Domain;
using FinanceApp.Repositories;

namespace FinanceApp.Facades
{
    public class OperationFacade
    {
        private Repository<Operation> repository;
        private BankAccountFacade bankAccountFacade;

        public OperationFacade(Repository<Operation> repository, BankAccountFacade bankAccountFacade)
        {
            this.repository = repository;
            this.bankAccountFacade = bankAccountFacade;
        }

        public Operation CreateOperation(string type, Guid bankAccountId, double amount, DateTime date, string description, Guid categoryId)
        {
            var operation = DomainFactory.CreateOperation(type, bankAccountId, amount, date, description, categoryId);
            repository.Add(operation.Id, operation);
            
            var account = bankAccountFacade.GetAccount(bankAccountId);
            if (account == null)
                throw new Exception("Счет не найден");

            if (type == "income")
                account.Balance += amount;
            else
                account.Balance -= amount;

            bankAccountFacade.UpdateAccount(account.Id, account.Name, account.Balance);
            return operation;
        }

        public void DeleteOperation(Guid id) => repository.Delete(id);
        public Operation GetOperation(Guid id) => repository.Get(id);
        public List<Operation> ListOperations() => repository.ListAll();
    }
}