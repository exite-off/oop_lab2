using StudentPerformanceApp.Models;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace StudentPerformanceApp.Services
{
    public class LinqToXmlAnalysisStrategy : IXmlAnalysisStrategy
    {
        public List<Student> Analyze(string xmlContent, Dictionary<string, string> searchCriteria)
        {
            var xDoc = XDocument.Parse(xmlContent);
            var students = from student in xDoc.Descendants("Student")
                           where searchCriteria.All(criteria =>
                                (string)student.Attribute(criteria.Key) != null &&
                                (string.IsNullOrEmpty(criteria.Value) || ((string)student.Attribute(criteria.Key)).ToLower().Contains(criteria.Value.ToLower()))
                           )
                           select new Student
                           {
                               FullName = (string)student.Attribute("FullName"),
                               Group = (string)student.Attribute("Group"),
                               Year = (string)student.Attribute("Year"),
                               Specialty = (string)student.Attribute("Specialty"),
                               AverageScore = (string)student.Attribute("AverageScore"),
                               HasDebt = (string)student.Attribute("HasDebt") ?? "N/A"
                           };
            return students.ToList();
        }
    }
}