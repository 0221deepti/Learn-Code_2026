using CleanCodeAssignments.Interfaces;
using CleanCodeAssignments.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace CleanCodeAssignments.Exporters
{
    public class CsvExporter : IDataExporter
    {
        public void Export(List<Record> records, string path)
        {
            var lines = new List<string>
            {
                "Id,Name,Value,Date"
            };

            lines.AddRange(records.Select(r =>
                $"{r.Id},{r.Name},{r.Value},{r.Date:yyyy-MM-dd}"));

            File.WriteAllLines(path, lines);
        }
    }
}