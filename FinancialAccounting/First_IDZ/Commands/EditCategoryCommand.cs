using System;
using FinanceApp.DI;

namespace FinanceApp.Commands
{
    public class EditCategoryCommand
    {
        private readonly dynamic categoryFacade;
        private readonly Guid categoryId;
        private readonly string newType;
        private readonly string newName;

        public EditCategoryCommand(dynamic categoryFacade, Guid categoryId, string newType, string newName)
        {
            this.categoryFacade = categoryFacade;
            this.categoryId = categoryId;
            this.newType = newType;
            this.newName = newName;
        }

        public void Execute()
        {
            try
            {
                categoryFacade.UpdateCategory(categoryId, newType, newName);
                Console.WriteLine("Категория успешно отредактирована.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка при редактировании категории: " + ex.Message);
            }
        }
    }
}