
using System;
using FinanceApp.DI;
using FinanceApp.Commands;
using System.Linq;

namespace FinanceApp
{
    class Program
    {
        static void Main(string[] args)
        {
            var container = new Container();

            while (true)
            {
                Console.WriteLine("\n=== Финансовый учет ===");
       
                Console.WriteLine("1. Создать счет");
                Console.WriteLine("2. Список счетов");
                Console.WriteLine("3. Удалить счет");
                Console.WriteLine("4. Отредактировать счет");
     
                Console.WriteLine("5. Создать категорию");
                Console.WriteLine("6. Список категорий");
                Console.WriteLine("7. Удалить категорию");
                Console.WriteLine("8. Отредактировать категорию");
               
                Console.WriteLine("9. Создать операцию");
                Console.WriteLine("10. Список операций");
       
                Console.WriteLine("11. Аналитика: разница доходов и расходов");
                Console.WriteLine("12. Аналитика: группировка по категориям");
     
                Console.WriteLine("13. Выход");
                Console.Write("Выберите опцию: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Введите название счета: ");
                        string accName = Console.ReadLine();
                        Console.Write("Введите начальный баланс: ");
                        string balanceStr = Console.ReadLine();
                        double balance;
                        if (!double.TryParse(balanceStr, out balance))
                            balance = 0.0;

                
                        var createAccountCmd = new TimingDecorator(new CreateAccountCommand(container.BankAccountFacade, accName, balance));
                        createAccountCmd.Execute();
                        break;

                    case "2":
                        var listAccountCmd = new TimingDecorator(new ListAccountsCommand(container.BankAccountFacade));
                        listAccountCmd.Execute();
                        break;

                    case "3":
                        try
                        {
                            var accounts = container.BankAccountFacade.ListAccounts();
                            if (accounts.Count == 0)
                            {
                                Console.WriteLine("Нет доступных счетов.");
                                break;
                            }
                            Console.WriteLine("Выберите счет для удаления:");
                            for (int i = 0; i < accounts.Count; i++)
                                Console.WriteLine($"{i + 1}. {accounts[i]}");

                            if (!int.TryParse(Console.ReadLine(), out int delIndex) || delIndex < 1 || delIndex > accounts.Count)
                            {
                                Console.WriteLine("Неверный выбор.");
                                break;
                            }
                            Guid accId = accounts[delIndex - 1].Id;
                            var deleteAccountCmd = new TimingDecorator(new DeleteAccountCommand(container.BankAccountFacade, accId));
                            deleteAccountCmd.Execute();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Ошибка: " + ex.Message);
                        }
                        break;

                    case "4":
                        try
                        {
                            var accounts = container.BankAccountFacade.ListAccounts();
                            if (accounts.Count == 0)
                            {
                                Console.WriteLine("Нет доступных счетов.");
                                break;
                            }
                            Console.WriteLine("Выберите счет для редактирования:");
                            for (int i = 0; i < accounts.Count; i++)
                                Console.WriteLine($"{i + 1}. {accounts[i]}");

                            if (!int.TryParse(Console.ReadLine(), out int editIndex) || editIndex < 1 || editIndex > accounts.Count)
                            {
                                Console.WriteLine("Неверный выбор.");
                                break;
                            }
                            Guid accId = accounts[editIndex - 1].Id;
                            Console.Write("Введите новое название счета: ");
                            string newAccName = Console.ReadLine();
                            Console.Write("Введите новый баланс счета: ");
                            if (!double.TryParse(Console.ReadLine(), out double newBalance))
                            {
                                Console.WriteLine("Неверный баланс.");
                                break;
                            }
                            var editAccountCmd = new TimingDecorator(new EditAccountCommand(container.BankAccountFacade, accId, newAccName, newBalance));
                            editAccountCmd.Execute();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Ошибка: " + ex.Message);
                        }
                        break;

                    case "5":
                        Console.Write("Введите название категории: ");
                        string catName = Console.ReadLine();
                        Console.Write("Введите тип категории (income/expense): ");
                        string catType = Console.ReadLine();
                        try
                        {
                         
                            var category = container.CategoryFacade.CreateCategory(catType, catName);
                            Console.WriteLine("Создана категория: " + category);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Ошибка: " + ex.Message);
                        }
                        break;

                    case "6":
                        var categories = container.CategoryFacade.ListCategories();
                        int idxCat = 1;
                        foreach (var cat in categories)
                        {
                            Console.WriteLine($"{idxCat++}. {cat}");
                        }
                        break;

                    case "7":
                        try
                        {
                            var categoriesList = container.CategoryFacade.ListCategories();
                            if (categoriesList.Count == 0)
                            {
                                Console.WriteLine("Нет доступных категорий.");
                                break;
                            }
                            Console.WriteLine("Выберите категорию для удаления:");
                            for (int i = 0; i < categoriesList.Count; i++)
                                Console.WriteLine($"{i + 1}. {categoriesList[i]}");

                            if (!int.TryParse(Console.ReadLine(), out int delCatIndex) || delCatIndex < 1 || delCatIndex > categoriesList.Count)
                            {
                                Console.WriteLine("Неверный выбор.");
                                break;
                            }
                            Guid catId = categoriesList[delCatIndex - 1].Id;
                            var deleteCategoryCmd = new TimingDecorator(new DeleteCategoryCommand(container.CategoryFacade, catId));
                            deleteCategoryCmd.Execute();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Ошибка: " + ex.Message);
                        }
                        break;

                    case "8":
                        try
                        {
                            var categoriesForEdit = container.CategoryFacade.ListCategories();
                            if (categoriesForEdit.Count == 0)
                            {
                                Console.WriteLine("Нет доступных категорий.");
                                break;
                            }
                            Console.WriteLine("Выберите категорию для редактирования:");
                            for (int i = 0; i < categoriesForEdit.Count; i++)
                                Console.WriteLine($"{i + 1}. {categoriesForEdit[i]}");

                            if (!int.TryParse(Console.ReadLine(), out int editCatIndex) || editCatIndex < 1 || editCatIndex > categoriesForEdit.Count)
                            {
                                Console.WriteLine("Неверный выбор.");
                                break;
                            }
                            Guid catId = categoriesForEdit[editCatIndex - 1].Id;
                            Console.Write("Введите новый тип категории (income/expense): ");
                            string newCatType = Console.ReadLine();
                            Console.Write("Введите новое название категории: ");
                            string newCatName = Console.ReadLine();
                            var editCategoryCmd = new TimingDecorator(new EditCategoryCommand(container.CategoryFacade, catId, newCatType, newCatName));
                            editCategoryCmd.Execute();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Ошибка: " + ex.Message);
                        }
                        break;

                    case "9":
                        try
                        {
                            var accounts = container.BankAccountFacade.ListAccounts();
                            if (accounts.Count == 0)
                            {
                                Console.WriteLine("Нет доступных счетов. Создайте счет сначала.");
                                break;
                            }
                            Console.WriteLine("Список счетов:");
                            for (int i = 0; i < accounts.Count; i++)
                                Console.WriteLine($"{i + 1}. {accounts[i]}");

                            Console.Write("Выберите номер счета: ");
                            if (!int.TryParse(Console.ReadLine(), out int accountIndex) || accountIndex < 1 || accountIndex > accounts.Count)
                            {
                                Console.WriteLine("Неверный номер счета.");
                                break;
                            }
                            Guid accId = accounts[accountIndex - 1].Id;

                            Console.Write("Введите тип операции (income/expense): ");
                            string opType = Console.ReadLine();
                            Console.Write("Введите сумму операции: ");
                            double amount = double.Parse(Console.ReadLine());
                            Console.Write("Введите дату операции (YYYY-MM-DD): ");
                            DateTime opDate = DateTime.Parse(Console.ReadLine());
                            Console.Write("Введите описание операции (опционально): ");
                            string opDesc = Console.ReadLine();
                            
                            var cats = container.CategoryFacade.ListCategories();
                            if (cats.Count == 0)
                            {
                                Console.WriteLine("Нет доступных категорий. Создайте категорию сначала.");
                                break;
                            }
                            Console.WriteLine("Список категорий:");
                            for (int i = 0; i < cats.Count; i++)
                                Console.WriteLine($"{i + 1}. {cats[i]}");

                            Console.Write("Выберите номер категории: ");
                            if (!int.TryParse(Console.ReadLine(), out int catIndex) || catIndex < 1 || catIndex > cats.Count)
                            {
                                Console.WriteLine("Неверный номер категории.");
                                break;
                            }
                            Guid catId = cats[catIndex - 1].Id;

                            var operation = container.OperationFacade.CreateOperation(opType, accId, amount, opDate, opDesc, catId);
                            Console.WriteLine("Создана операция: " + operation);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Ошибка: " + ex.Message);
                        }
                        break;

                    case "10":
                        var operations = container.OperationFacade.ListOperations();
                        foreach (var op in operations)
                            Console.WriteLine(op);
                        break;

                    case "11":
                        try
                        {
                            Console.Write("Введите начальную дату (YYYY-MM-DD): ");
                            DateTime startDate = DateTime.Parse(Console.ReadLine());
                            Console.Write("Введите конечную дату (YYYY-MM-DD): ");
                            DateTime endDate = DateTime.Parse(Console.ReadLine());
                            double diff = container.AnalyticsFacade.CalculateIncomeExpenseDifference(startDate, endDate);
                            Console.WriteLine("Разница доходов и расходов: " + diff);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Ошибка: " + ex.Message);
                        }
                        break;

                    case "12":
                        var grouped = container.AnalyticsFacade.GroupByCategory();
                        Console.WriteLine("Группировка по категориям:");
                        foreach (var kvp in grouped)
                            Console.WriteLine($"{kvp.Key}: {kvp.Value}");
                        break;

                    case "13":
                        Console.WriteLine("Выход.");
                        return;

                    default:
                        Console.WriteLine("Неверный выбор.");
                        break;
                }
            }
        }
    }
}
