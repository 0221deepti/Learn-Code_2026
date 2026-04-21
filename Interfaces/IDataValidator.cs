using CleanCodeAssignments.Models;

namespace CleanCodeAssignments.Interfaces
{
    public interface IDataValidator
    {
        bool Validate(Record record);
    }
}