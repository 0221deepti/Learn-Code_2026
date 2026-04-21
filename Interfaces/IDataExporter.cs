using CleanCodeAssignments.Models;
using System.Collections.Generic;

namespace CleanCodeAssignments.Interfaces
{
    public interface IDataExporter
    {
        void Export(List<Record> records, string path);
    }
}