using System.Linq;
using System.Xml.Linq;

namespace Nato.Cms.App.Web.Helpers
{
    public static class XDocumentExtensions
    {
        public static void SetElementValue(this XDocument xDocument, string elementLocalName, string newValue)
        {
            var documentNumberElement = xDocument.Descendants().First(element => element.Name.LocalName == elementLocalName);
            documentNumberElement.Value = newValue;
        }
    }
}