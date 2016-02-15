using System.Xml;
using System.Xml.Linq;

namespace Nato.Cms.Common.WordAutomation.Xml
{
    /// <summary>
    /// This static class provides extension methods to XmlDocument and XDocument classes for quick conversion between the two types 
    /// </summary>
    public static class XMLDocumentConversions
    {
        public static XmlDocument ToXmlDocument(this XDocument xDocument)
        {
            var xmlDocument = new XmlDocument();
            using (var xmlReader = xDocument.CreateReader())
            {
                xmlDocument.Load(xmlReader);
            }

            return xmlDocument;
        }

        public static XDocument ToXDocument(this XmlDocument xmlDocument)
        {
            using (var nodeReader = new XmlNodeReader(xmlDocument))
            {
                nodeReader.MoveToContent();
                return XDocument.Load(nodeReader);
            }
        }
    }
}
