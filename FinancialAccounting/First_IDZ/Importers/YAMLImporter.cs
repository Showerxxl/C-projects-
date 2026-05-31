using System.IO;
using YamlDotNet.Serialization;

namespace FinanceApp.Importers
{
    public class YAMLImporter : DataImporter
    {
        protected override object ParseData(string data)
        {
            var deserializer = new Deserializer();
            return deserializer.Deserialize(new StringReader(data));
        }
    }
}