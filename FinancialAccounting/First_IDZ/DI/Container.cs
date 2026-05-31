using FinanceApp.Domain;
using FinanceApp.Facades;
using FinanceApp.Repositories;

namespace FinanceApp.DI
{
    public class Container
    {
        public BankAccountRepositoryProxy BankAccountRepository { get; private set; }
        public Repository<Category> CategoryRepository { get; private set; }
        public Repository<Operation> OperationRepository { get; private set; }

        public BankAccountFacade BankAccountFacade { get; private set; }
        public CategoryFacade CategoryFacade { get; private set; }
        public OperationFacade OperationFacade { get; private set; }
        public AnalyticsFacade AnalyticsFacade { get; private set; }

        public Container()
        {
            BankAccountRepository = new BankAccountRepositoryProxy(new Repository<BankAccount>());
            CategoryRepository = new Repository<Category>();
            OperationRepository = new Repository<Operation>();

            BankAccountFacade = new BankAccountFacade(BankAccountRepository);
            CategoryFacade = new CategoryFacade(CategoryRepository);
            OperationFacade = new OperationFacade(OperationRepository, BankAccountFacade);
            AnalyticsFacade = new AnalyticsFacade(OperationFacade, CategoryFacade);
        }
    }
}