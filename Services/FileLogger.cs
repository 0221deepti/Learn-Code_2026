using CleanCodeAssignments.Interfaces;
using System;

namespace CleanCodeAssignments.Services
{
    public class FileLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine($"[{DateTime.Now}] {message}");
        }
    }
}