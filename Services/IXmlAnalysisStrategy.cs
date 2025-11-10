using StudentPerformanceApp.Models;
using System.Collections.Generic;

namespace StudentPerformanceApp.Services
{
    public interface IXmlAnalysisStrategy
    {
        List<Student> Analyze(string xmlContent, Dictionary<string, string> searchCriteria);
    }
}