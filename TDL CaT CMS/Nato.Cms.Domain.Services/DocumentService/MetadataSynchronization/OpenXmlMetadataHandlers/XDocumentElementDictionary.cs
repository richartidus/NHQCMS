using System;
using System.IO;
using System.Xml.Linq;
using Nato.Cms.Domain.Services.DocumentService.Extensions;

namespace Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.OpenXmlMetadataHandlers
{
    /// <summary>
    /// Class to allow manipulation of element values in an XDocument using key pairs.
    /// </summary>
    public class XDocumentElementDictionary
    {
        /// <summary>
        /// The XML document containing the elements.
        /// </summary>
        private readonly XDocument m_serverPropertiesXDocument;

        /// <summary>
        /// Creates a new XDocumentElementDictionary.
        /// </summary>
        /// <param name="serverPropertiesXDocument">The XDocument backing store.</param>
        public XDocumentElementDictionary(XDocument serverPropertiesXDocument)
        {
            m_serverPropertiesXDocument = serverPropertiesXDocument;
        }

        /// <summary>
        /// Get/set a specific elements value.
        /// </summary>
        /// <param name="elementName">The name of the element to update.</param>
        /// <returns>Value of the requested element.</returns>
        public string this[string elementName]
        {
            get
            {
                return m_serverPropertiesXDocument.GetElementValue(elementName).GetWhitespaceAsNull();
            }

            set
            {
                if (value != null)
                {
                    m_serverPropertiesXDocument.SetElementValue(elementName, value);
                }

                RemoveNilAttributeIfValueNotNull(elementName, value);
            }
        }

        /// <summary>
        /// Removes the xsi:nil attribute from an element if the value is not set to null/whitespace.
        /// </summary>
        /// <param name="elementName">The element being set.</param>
        /// <param name="value">The new value being set.</param>
        private void RemoveNilAttributeIfValueNotNull(string elementName, string value)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                var element = m_serverPropertiesXDocument.GetElementByLocalName(elementName);
                try
                {
                    element.SetElementAttribute("nil", null);
                }
                catch (InvalidOperationException)
                {
                    // Not all will have nil attribute. This is expected.
                }
            }
        }

        /// <summary>
        /// Saves the XDocument backing store to a stream.
        /// </summary>
        /// <param name="targetStream">The stream to save the XDocument in.</param>
        public void Save(Stream targetStream)
        {
            m_serverPropertiesXDocument.Save(targetStream);
            targetStream.SetLength(targetStream.Position);
        }
    }
}
