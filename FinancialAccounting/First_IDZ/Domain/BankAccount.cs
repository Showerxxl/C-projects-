using System;

namespace FinanceApp.Domain
{
    public class BankAccount
    {
        public Guid Id { get; set; }  
        public string Name { get; set; }
        public double Balance { get; set; }

      
        public BankAccount(string name, double balance = 0.0)
        {
            Id = Guid.NewGuid(); 
            Name = name;
            Balance = balance;
        }

        
        public BankAccount(Guid id, string name, double balance = 0.0)
        {
            Id = id;
            Name = name;
            Balance = balance;
        }

        public override string ToString() => $"BankAccount(Id={Id}, Name='{Name}', Balance={Balance})";
    }
}