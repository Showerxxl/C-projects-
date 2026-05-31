using System;
using System.Collections.Generic;
using FinanceApp.Domain;

namespace FinanceApp.Repositories
{
    public class BankAccountRepositoryProxy
    {
        private Repository<BankAccount> repository;
        private Dictionary<Guid, BankAccount> cache = new Dictionary<Guid, BankAccount>();

        public BankAccountRepositoryProxy(Repository<BankAccount> repository)
        {
            this.repository = repository;
        }

        public void Add(BankAccount account)
        {
            repository.Add(account.Id, account);
            cache[account.Id] = account;
        }

        public BankAccount Get(Guid id)
        {
            if (cache.ContainsKey(id))
                return cache[id];

            var account = repository.Get(id);
            if (account != null)
                cache[id] = account;

            return account;
        }

        public void Update(BankAccount account)
        {
            repository.Update(account.Id, account);
            cache[account.Id] = account;
        }

        public void Delete(Guid id)
        {
            repository.Delete(id);
            cache.Remove(id);
        }

        public List<BankAccount> ListAll() => repository.ListAll();
    }
}