using System.IO;
using System.Xml.Linq;
using Nato.Cms.Domain.Services.DocumentService.Extensions;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers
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
            get { return m_serverPropertiesXDocument.GetElementValue(elementName); }
            set { m_serverPropertiesXDocument.SetElementValue(elementName, value); }
        }

        /// <summary>
        /// Saves the XDocument backing store to a stream.
        /// </summary>
        /// <param name="targetStream">The stream to save the XDocument in.</param>
        public void Save(Stream targetStream)
        {
            m_serverPropertiesXDocument.Save(targetStream);
        }
    }
}
