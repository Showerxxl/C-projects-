namespace FinanceApp.Exporters
{
    public abstract class ExportVisitor
    {
        public abstract string Visit(object data);
    }
}