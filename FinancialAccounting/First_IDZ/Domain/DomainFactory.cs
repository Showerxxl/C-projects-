using System;

namespace FinanceApp.Domain
{
    public static class DomainFactory
    {
        public static BankAccount CreateBankAccount(string name, double balance = 0.0)
        {
            var account = new BankAccount(Guid.NewGuid(), name, balance);
            return account;
        }

        public static Category CreateCategory(string type, string name)
        {
            var category = new Category(Guid.NewGuid(), type, name);
            return category;
        }
        
        public static Operation CreateOperation(string type, Guid bankAccountId, double amount, DateTime date, string description, Guid categoryId)
        {
            var operation = new Operation(Guid.NewGuid(), type, bankAccountId, amount, date, description, categoryId);
            return operation;
        }
    }
}