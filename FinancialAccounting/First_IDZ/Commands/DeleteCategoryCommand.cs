using System;
using FinanceApp.DI;

namespace FinanceApp.Commands
{
    public class DeleteCategoryCommand
    {
        private readonly dynamic categoryFacade;
        private readonly Guid categoryId;

        public DeleteCategoryCommand(dynamic categoryFacade, Guid categoryId)
        {
            this.categoryFacade = categoryFacade;
            this.categoryId = categoryId;
        }

        public void Execute()
        {
            try
            {
                categoryFacade.DeleteCategory(categoryId);
                Console.WriteLine("Категория успешно удалена.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка при удалении категории: " + ex.Message);
            }
        }
    }
}