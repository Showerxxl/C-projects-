using System;
using System.Collections.Generic;
using FinanceApp.Domain;
using FinanceApp.Repositories;

namespace FinanceApp.Facades
{
    public class BankAccountFacade
    {
        private BankAccountRepositoryProxy repository;

        public BankAccountFacade(BankAccountRepositoryProxy repository)
        {
            this.repository = repository;
        }

        public BankAccount CreateAccount(string name, double balance = 0.0)
        {
            var account = DomainFactory.CreateBankAccount(name, balance);
            repository.Add(account);
            return account;
        }

        public BankAccount UpdateAccount(Guid id, string name = null, double? balance = null)
        {
            var account = repository.Get(id);
            if (account == null)
                throw new Exception("Счет не найден");
            if (name != null)
                account.Name = name;
            if (balance != null)
                account.Balance = balance.Value;
            repository.Update(account);
            return account;
        }

        public void DeleteAccount(Guid id) => repository.Delete(id);
        public BankAccount GetAccount(Guid id) => repository.Get(id);
        public List<BankAccount> ListAccounts() => repository.ListAll();
    }
}