using StudentPerformanceApp.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;

namespace StudentPerformanceApp.Services
{
    public class SaxAnalysisStrategy : IXmlAnalysisStrategy
    {
        public List<Student> Analyze(string xmlContent, Dictionary<string, string> searchCriteria)
        {
            var students = new List<Student>();
            using (var reader = XmlReader.Create(new StringReader(xmlContent)))
            {
                while (reader.Read())
                {
                    if (reader.NodeType == XmlNodeType.Element && reader.Name == "Student")
                    {
                        var attributes = new Dictionary<string, string>();
                        if (reader.HasAttributes)
                        {
                            for (int i = 0; i < reader.AttributeCount; i++)
                            {
                                reader.MoveToAttribute(i);
                                attributes.Add(reader.Name, reader.Value);
                            }
                        }

                        bool matches = searchCriteria.All(criteria =>
                            attributes.ContainsKey(criteria.Key) &&
                            (string.IsNullOrEmpty(criteria.Value) || attributes[criteria.Key].ToLower().Contains(criteria.Value.ToLower()))
                        );

                        if (matches)
                        {
                            students.Add(new Student
                            {
                                FullName = attributes.GetValueOrDefault("FullName"),
                                Group = attributes.GetValueOrDefault("Group"),
                                Year = attributes.GetValueOrDefault("Year"),
                                Specialty = attributes.GetValueOrDefault("Specialty"),
                                AverageScore = attributes.GetValueOrDefault("AverageScore"),
                                HasDebt = attributes.GetValueOrDefault("HasDebt", "N/A")
                            });
                        }
                    }
                }
            }
            return students;
        }
    }
}