using YamlDotNet.Serialization;

namespace FinanceApp.Exporters
{
    public class YAMLExportVisitor : ExportVisitor
    {
        public override string Visit(object data)
        {
            var serializer = new Serializer();
            return serializer.Serialize(data);
        }
    }
}