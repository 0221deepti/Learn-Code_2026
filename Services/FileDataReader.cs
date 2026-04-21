using CleanCodeAssignments.Interfaces;
using System.Collections.Generic;
using System.IO;

namespace CleanCodeAssignments.Services
{
    public class FileDataReader : IDataReader
    {
        public List<string> Read(string filePath)
        {
            return new List<string>(File.ReadAllLines(filePath));
        }
    }
}