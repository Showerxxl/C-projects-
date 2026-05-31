using System.IO;

namespace FinanceApp.Importers
{
    public abstract class DataImporter
    {
        public object ImportData(string filePath)
        {
            string data = File.ReadAllText(filePath);
            return ParseData(data);
        }
        protected abstract object ParseData(string data);
    }
}