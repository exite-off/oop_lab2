using System.IO;
using System.Xml.Xsl;

namespace StudentPerformanceApp.Services
{
    public class XmlTransformer
    {
        public string Transform(string xmlPath, string xsltPath)
        {
            var transformedHtmlPath = Path.Combine(Path.GetTempPath(), "students.html");

            var xslt = new XslCompiledTransform();
            xslt.Load(xsltPath);

            xslt.Transform(xmlPath, transformedHtmlPath);

            return transformedHtmlPath;
        }
    }
}