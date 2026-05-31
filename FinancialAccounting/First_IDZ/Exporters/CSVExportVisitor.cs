using System;
using System.Collections.Generic;
using System.Linq;

namespace FinanceApp.Exporters
{
    public class CSVExportVisitor : ExportVisitor
    {
        public override string Visit(object data)
        {
            var list = data as List<Dictionary<string, string>>;
            if (list == null || list.Count == 0)
                return "";
            var headers = list[0].Keys.ToList();
            var lines = new List<string> { string.Join(",", headers) };
            foreach (var dict in list)
            {
                var line = string.Join(",", headers.Select(h => dict[h]));
                lines.Add(line);
            }
            return string.Join(Environment.NewLine, lines);
        }
    }
}