using System;
using System.Linq;
using System.Xml.Linq;

namespace Nato.Cms.Domain.Services.DocumentService.Extensions
{
    /// <summary>
    /// Extension methods for the XDocument class.
    /// </summary>
    static class XDocumentExtensions
    {
        /// <summary>
        /// Finds the first element with the passed name and assigns it a new value.
        /// </summary>
        /// <param name="xDocument">The document the method is running on.</param>
        /// <param name="elementLocalName">The XML local name of the element to update.</param>
        /// <param name="newValue">Value to change the element to.</param>
        /// <exception cref="InvalidOperationException">Thrown if the XML element cannot be found.</exception>
        public static void SetElementValue(this XDocument xDocument, string elementLocalName, string newValue)
        {
            var documentNumberElement = xDocument.Descendants().First(element => element.Name.LocalName == elementLocalName);
            documentNumberElement.Value = newValue;
        }
    }
}