using System.Text.Json;

namespace FinanceApp.Importers
{
    public class JSONImporter : DataImporter
    {
        protected override object ParseData(string data)
        {
            return JsonSerializer.Deserialize<object>(data);
        }
    }
}