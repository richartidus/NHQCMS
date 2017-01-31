using System;
using System.Linq;
using System.Xml.Linq;

namespace Nato.Cms.Domain.Services.DocumentService.Extensions
{
    /// <summary>
    /// Extension methods for the XDocument class.
    /// </summary>
    internal static class XDocumentExtensions
    {
        /// <summary>
        /// Finds the element with the passed name and assigns it a new value.
        /// </summary>
        /// <param name="xDocument">The document the method is running on.</param>
        /// <param name="elementLocalName">The XML local name of the element to update.</param>
        /// <param name="newValue">Value to change the element to.</param>
        /// <exception cref="InvalidOperationException">
        /// Thrown if the XML element cannot be found or if there is more than one instance of the element.
        /// </exception>
        public static void SetElementValue(this XDocument xDocument, string elementLocalName, string newValue)
        {
            xDocument.GetElementByLocalName(elementLocalName).Value = newValue;
        }

        /// <summary>
        /// Finds the element with the passed name and returns its value.
        /// </summary>
        /// <param name="xDocument">The document the method is running on.</param>
        /// <param name="elementLocalName">The XML local name of the element to get.</param>
        /// <returns>String value of the element.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown if the XML element cannot be found or if there is more than one instance of the element.
        /// </exception>
        public static string GetElementValue(this XDocument xDocument, string elementLocalName)
        {
            return xDocument.GetElementByLocalName(elementLocalName).Value;
        }

        /// <summary>
        /// Finds the element with the passed name and returns its value.
        /// </summary>
        /// <param name="xElement">The document the method is running on.</param>
        /// <param name="attributeName">The XML local name of the attribute to get.</param>
        /// <param name="value">The new value for the attribute (or null to delete the attribute).</param>
        /// <exception cref="InvalidOperationException">
        /// Thrown if the XML attribute cannot be found or if there is more than one instance of the element.
        /// </exception>
        public static void SetElementAttribute(this XElement xElement, string attributeName, string namespaceName, object value)
        {
            var attribute = xElement
                .Attributes()
                .SingleOrDefault(xAttribute => xAttribute.Name.LocalName == attributeName);

            if (attribute == null && value != null)
            {
                attribute = new XAttribute($"{{{namespaceName}}}{attributeName}", value);
            }

            if (attribute != null)
            {
                xElement.SetAttributeValue(attribute.Name, value);
            }
        }

        /// <summary>
        /// Searches for an XElement by the LocalName property.
        /// </summary>
        /// <param name="xContainer">The XML container to look for the element within.</param>
        /// <param name="elementLocalName">The LocalName to look for.</param>
        /// <returns>XElement with the requested LocalName.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown if the XML element cannot be found or if there is more than one instance of the element.
        /// </exception>
        public static XElement GetElementByLocalName(this XContainer xContainer, string elementLocalName)
        {
            return xContainer.Descendants().Single(element => element.Name.LocalName == elementLocalName);
        }
    }
}
