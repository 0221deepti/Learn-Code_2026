using CleanCodeAssignments.Interfaces;
using CleanCodeAssignments.Models;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace CleanCodeAssignments.Exporters
{
    public class JsonExporter : IDataExporter
    {
        public void Export(List<Record> records, string path)
        {
            var json = JsonSerializer.Serialize(records);
            File.WriteAllText(path, json);
        }
    }
}