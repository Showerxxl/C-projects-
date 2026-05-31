using System;

namespace FinanceApp.Domain
{
    public class Operation
    {
        public Guid Id { get; set; }  
        public string Type { get; set; }  
        public Guid BankAccountId { get; set; }
        public double Amount { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public Guid CategoryId { get; set; }

        public Operation(Guid id, string type, Guid bankAccountId, double amount, DateTime date, string description, Guid categoryId)
        {
            if (amount < 0)
                throw new ArgumentException("Сумма операции должна быть неотрицательной");
            if (type != "income" && type != "expense")
                throw new ArgumentException("Тип операции должен быть 'income' или 'expense'");
            
            Id = id;
            Type = type;
            BankAccountId = bankAccountId;
            Amount = amount;
            Date = date;
            Description = description;
            CategoryId = categoryId;
        }

        public override string ToString() => 
            $"Operation(Id={Id}, Type='{Type}', BankAccountId={BankAccountId}, Amount={Amount}, Date={Date:yyyy-MM-dd}, CategoryId={CategoryId})";
    }
}