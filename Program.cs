using CleanCodeAssignments.Core;
using CleanCodeAssignments.Exporters;
using CleanCodeAssignments.Interfaces;
using CleanCodeAssignments.Services;
using System;
using System.Collections.Generic;
using System.IO;

namespace CleanCodeAssignments
{
    class Program
    {
        static void Main(string[] args)
        {
            string input = "input.csv";
            GenerateSampleData(input);

            IDataReader reader = new FileDataReader();
            IDataValidator validator = new DataValidator();
            IDataTransformer transformer = new DataTransformer();
            ILogger logger = new FileLogger();

            var processor = new DataProcessor(reader, validator, transformer, logger);
            var records = processor.Process(input);

            IDataExporter jsonExporter = new JsonExporter();
            IDataExporter xmlExporter = new XmlExporter();
            IDataExporter csvExporter = new CsvExporter();

            jsonExporter.Export(records, "output.json");
            xmlExporter.Export(records, "output.xml");
            csvExporter.Export(records, "output.csv");

            Console.WriteLine("Processing Completed.");
        }

        static void GenerateSampleData(string path)
        {
            var lines = new List<string>();

            for (int i = 1; i <= 20; i++)
            {
                lines.Add($"ID{i},Item{i},{i * 10},{DateTime.Now:yyyy-MM-dd}");
            }

            File.WriteAllLines(path, lines);
        }
    }
}