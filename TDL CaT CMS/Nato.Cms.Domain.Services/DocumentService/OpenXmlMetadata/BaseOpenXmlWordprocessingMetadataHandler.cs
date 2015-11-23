using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;
using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadata
{
    /// <summary>
    /// Class for working with metadata in an OpenXmlWordprocessing object.
    /// </summary>
    class BaseOpenXmlWordprocessingMetadataHandler
    {
        /// <summary>
        /// The XML namespace that is used within the Office server properties XML document.
        /// </summary>
        private const string WORD_SERVER_PROPERTIES_XML_NAMESPACE =
            "http://schemas.microsoft.com/office/2006/metadata/properties";

        /// <summary>
        /// The XmlPart of the document containing the server properties.
        /// </summary>
        private readonly CustomXmlPart m_serverPropertiesPart;

        /// <summary>
        /// The XML containing the server properties.
        /// </summary>
        private readonly XDocument m_serverPropertiesXDocument;

        /// <summary>
        /// The releasability property of the document.
        /// </summary>
        public string Releasability
        {
            get { return GetServerDocumentPropertyValue("Releasability"); }
        }

        /// <summary>
        /// Creates a new handler to work with properties within an OpenXML word processing document.
        /// </summary>
        /// <param name="wordprocessingDocument">The document containing the properties to work with.</param>
        public BaseOpenXmlWordprocessingMetadataHandler(WordprocessingDocument wordprocessingDocument)
        {
            m_serverPropertiesPart = GetCustomXmlPartByNamespace(wordprocessingDocument.MainDocumentPart.CustomXmlParts,
                WORD_SERVER_PROPERTIES_XML_NAMESPACE);
            m_serverPropertiesXDocument = XDocument.Load(m_serverPropertiesPart.GetStream());
        }

        /// <summary>
        /// Gets the value of a server property.
        /// </summary>
        /// <param name="propertyName">The Id of the property to get the value of.</param>
        /// <returns>Value of the requested property.</returns>
        private string GetServerDocumentPropertyValue(string propertyName)
        {
            return m_serverPropertiesXDocument.GetElementValue(propertyName);
        }

        /// <summary>
        /// Sets the SharePoint Server document properties on a document.
        /// Document must be saved to commit changes made by this function.
        /// </summary>
        /// <param name="properties">The properties to set in the document.</param>
        public void SetServerDocumentProperties(Dictionary<string, string> properties)
        {
            foreach (var property in properties)
            {
                m_serverPropertiesXDocument.SetElementValue(property.Key, property.Value);
            }

            CommitChanges();
        }

        /// <summary>
        /// Finds an Custom XML Part in an OpenXML document by it's root namespace.
        /// </summary>
        /// <param name="customXmlParts">Collection of CustomXmlPart to search in.</param>
        /// <param name="namespaceUri">The root XML namespace to find.</param>
        /// <returns>Custom XML Part that contains the passed root namespace.</returns>
        /// <exception cref="CustomXmlPartNotFoundException">Thrown if the Custom XML Part cannot be found.</exception>
        private static CustomXmlPart GetCustomXmlPartByNamespace(IEnumerable<CustomXmlPart> customXmlParts, string namespaceUri)
        {
            foreach (var xmlPart in customXmlParts)
            {
                using (var xmlPartStream = xmlPart.GetStream(FileMode.Open, FileAccess.Read))
                {
                    var xDocument = XDocument.Load(xmlPartStream);

                    if (xDocument.Root != null && xDocument.Root.Name.Namespace == namespaceUri)
                    {
                        return xmlPart;
                    }
                }
            }

            throw new CustomXmlPartNotFoundException(string.Format(
                "The root namespace {0} could not be found in any of the passed Custom XML Parts.", namespaceUri));
        }

        /// <summary>
        /// Saves changes made to the server properties XDocument to the CustomXmlPart.
        /// </summary>
        private void CommitChanges()
        {
            m_serverPropertiesXDocument.Save(m_serverPropertiesPart.GetStream(FileMode.OpenOrCreate, FileAccess.ReadWrite));
        }
    }
}
