using System;
using System.Collections.Generic;
using FinanceApp.Domain;
using FinanceApp.Repositories;

namespace FinanceApp.Facades
{
    public class CategoryFacade
    {
        private Repository<Category> repository;

        public CategoryFacade(Repository<Category> repository)
        {
            this.repository = repository;
        }

        public Category CreateCategory(string type, string name)
        {
            var category = DomainFactory.CreateCategory(type, name);
            repository.Add(category.Id, category);
            return category;
        }

        public Category UpdateCategory(Guid id, string type = null, string name = null)
        {
            var category = repository.Get(id);
            if (category == null)
                throw new Exception("Категория не найдена");
            if (type != null)
                category.Type = type;
            if (name != null)
                category.Name = name;
            repository.Update(id, category);
            return category;
        }

        public void DeleteCategory(Guid id) => repository.Delete(id);
        public Category GetCategory(Guid id) => repository.Get(id);
        public List<Category> ListCategories() => repository.ListAll();
    }
}