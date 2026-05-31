using System;
using System.Collections.Generic;

namespace FinanceApp.Importers
{
    public class CSVImporter : DataImporter
    {
        protected override object ParseData(string data)
        {
            var lines = data.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            if (lines.Length == 0) return null;
            var headers = lines[0].Split(',');
            var list = new List<Dictionary<string, string>>();
            for (int i = 1; i < lines.Length; i++)
            {
                var values = lines[i].Split(',');
                var dict = new Dictionary<string, string>();
                for (int j = 0; j < headers.Length; j++)
                    dict[headers[j]] = (j < values.Length) ? values[j] : "";
                list.Add(dict);
            }
            return list;
        }
    }
}