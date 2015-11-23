using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;
using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadata
{
    class BaseOpenXmlMetadataHandler
    {
        /// <summary>
        /// The XML namespace that is used within the Office server properties XML document.
        /// </summary>
        private const string WORD_SERVER_PROPERTIES_XML_NAMESPACE =
            "http://schemas.microsoft.com/office/2006/metadata/properties";

        private readonly WordprocessingDocument m_wordprocessingDocument;

        public BaseOpenXmlMetadataHandler(WordprocessingDocument wordprocessingDocument)
        {
            m_wordprocessingDocument = wordprocessingDocument;
        }

        /// <summary>
        /// Sets the SharePoint Server document properties on a document.
        /// Document must be saved to commit changes made by this function.
        /// </summary>
        /// <param name="properties">The properties to set in the document.</param>
        public void SetServerDocumentProperties(Dictionary<string, string> properties)
        {
            var propertiesPart = GetCustomXmlPartByNamespace(m_wordprocessingDocument.MainDocumentPart.CustomXmlParts,
                WORD_SERVER_PROPERTIES_XML_NAMESPACE);
            var propertiesXDocument = XDocument.Load(propertiesPart.GetStream());

            foreach (var property in properties)
            {
                propertiesXDocument.SetElementValue(property.Key, property.Value);
            }

            propertiesXDocument.Save(propertiesPart.GetStream(FileMode.OpenOrCreate, FileAccess.ReadWrite));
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
    }
}
