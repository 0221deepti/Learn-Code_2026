using CleanCodeAssignments.Interfaces;
using CleanCodeAssignments.Models;

namespace CleanCodeAssignments.Services
{
    public class DataValidator : IDataValidator
    {
        public bool Validate(Record record)
        {
            if (string.IsNullOrWhiteSpace(record.Id))
                return false;

            if (string.IsNullOrWhiteSpace(record.Name))
                return false;

            return true;
        }
    }
}