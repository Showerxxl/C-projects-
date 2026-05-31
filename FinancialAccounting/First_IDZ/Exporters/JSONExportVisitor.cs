using System.Text.Json;

namespace FinanceApp.Exporters
{
    public class JSONExportVisitor : ExportVisitor
    {
        public override string Visit(object data)
        {
            return JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        }
    }
}