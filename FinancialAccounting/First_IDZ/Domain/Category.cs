using System;

namespace FinanceApp.Domain
{
    public class Category
    {
        public Guid Id { get; set; }  
        public string Type { get; set; }  
        public string Name { get; set; }

        public Category(Guid id, string type, string name)
        {
            if (type != "income" && type != "expense")
                throw new ArgumentException("Тип категории должен быть 'income' или 'expense'");
            
            Id = id;
            Type = type;
            Name = name;
        }

        public override string ToString() => $"Category(Id={Id}, Type='{Type}', Name='{Name}')";
    }
}