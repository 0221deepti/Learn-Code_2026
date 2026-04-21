using CleanCodeAssignments.Interfaces;
using CleanCodeAssignments.Models;

namespace CleanCodeAssignments.Services
{
    public class DataTransformer : IDataTransformer
    {
        public void Transform(Record record)
        {
            record.Name = record.Name.ToUpper();
        }
    }
}