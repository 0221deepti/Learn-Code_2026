using System.Collections.Generic;

namespace CleanCodeAssignments.Interfaces
{
    public interface IDataReader
    {
        List<string> Read(string filePath);
    }
}