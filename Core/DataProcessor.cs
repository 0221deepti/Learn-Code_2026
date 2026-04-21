using CleanCodeAssignments.Interfaces;
using CleanCodeAssignments.Models;
using System;
using System.Collections.Generic;

namespace CleanCodeAssignments.Core
{
    public class DataProcessor
    {
        private readonly IDataReader reader;
        private readonly IDataValidator validator;
        private readonly IDataTransformer transformer;
        private readonly ILogger logger;

        public DataProcessor(
            IDataReader reader,
            IDataValidator validator,
            IDataTransformer transformer,
            ILogger logger)
        {
            this.reader = reader;
            this.validator = validator;
            this.transformer = transformer;
            this.logger = logger;
        }

        public List<Record> Process(string filePath)
        {
            var lines = reader.Read(filePath);
            var records = new List<Record>();

            foreach (var line in lines)
            {
                var parts = line.Split(',');

                if (parts.Length < 3)
                    continue;

                var record = new Record
                {
                    Id = parts[0],
                    Name = parts[1],
                    Value = double.Parse(parts[2]),
                    Date = parts.Length > 3 ? DateTime.Parse(parts[3]) : DateTime.Now
                };

                if (!validator.Validate(record))
                    continue;

                transformer.Transform(record);

                records.Add(record);
            }

            logger.Log($"Processed {records.Count} records");
            return records;
        }
    }
}