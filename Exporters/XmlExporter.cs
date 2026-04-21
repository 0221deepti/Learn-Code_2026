using CleanCodeAssignments.Interfaces;
using CleanCodeAssignments.Models;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace CleanCodeAssignments.Exporters
{
    public class XmlExporter : IDataExporter
    {
        public void Export(List<Record> records, string path)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<Record>));
            using var writer = new StreamWriter(path);
            serializer.Serialize(writer, records);
        }
    }
}