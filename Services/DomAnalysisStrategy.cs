using StudentPerformanceApp.Models;
using System.Collections.Generic;
using System.Linq;
using System.Xml;

namespace StudentPerformanceApp.Services
{
    public class DomAnalysisStrategy : IXmlAnalysisStrategy
    {
        public List<Student> Analyze(string xmlContent, Dictionary<string, string> searchCriteria)
        {
            var students = new List<Student>();
            var xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(xmlContent);

            XmlNodeList studentNodes = xmlDoc.SelectNodes("//Student");

            foreach (XmlNode node in studentNodes)
            {
                bool matches = searchCriteria.All(criteria =>
                    node.Attributes[criteria.Key] != null &&
                    (string.IsNullOrEmpty(criteria.Value) || node.Attributes[criteria.Key].Value.ToLower().Contains(criteria.Value.ToLower()))
                );

                if (matches)
                {
                    students.Add(new Student
                    {
                        FullName = node.Attributes["FullName"]?.Value,
                        Group = node.Attributes["Group"]?.Value,
                        Year = node.Attributes["Year"]?.Value,
                        Specialty = node.Attributes["Specialty"]?.Value,
                        AverageScore = node.Attributes["AverageScore"]?.Value,
                        HasDebt = node.Attributes["HasDebt"]?.Value ?? "N/A"
                    });
                }
            }
            return students;
        }
    }
}