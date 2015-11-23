using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;
using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Services.DocumentService.Extensions;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadata
{
    /// <summary>
    /// Class for working with metadata in an OpenXmlWordprocessing object.
    /// Also contains base properties used by all documents.
    /// </summary>
    class BaseOpenXmlWordprocessingMetadataHandler
    {
        /// <summary>
        /// The XML namespace that is used within the Office server properties XML document.
        /// </summary>
        private const string OFFICE_SERVER_PROPERTIES_XML_NAMESPACE =
            "http://schemas.microsoft.com/office/2006/metadata/properties";

        /// <summary>
        /// The XmlPart of the document containing the server properties.
        /// </summary>
        private readonly CustomXmlPart m_serverPropertiesPart;

        /// <summary>
        /// The server properties of the document.
        /// </summary>
        private readonly XDocumentElementDictionary m_serverProperties;

        /// <summary>
        /// The Releasability server property of the document.
        /// </summary>
        public string Releasability
        {
            get { return m_serverProperties["Releasability"]; }
            set { m_serverProperties["Releasability"] = value; }
        }

        /// <summary>
        /// The Classification server property of the document.
        /// </summary>
        public string Classification
        {
            get { return m_serverProperties["Classification"]; }
            set { m_serverProperties["Classification"] = value; }
        }

        /// <summary>
        /// The DocumentDate server property of the document.
        /// </summary>
        public DateTime DocumentDate
        {
            get { return DateTime.Parse(m_serverProperties["DocumentDate"]); }
            set { m_serverProperties["DocumentDate"] = value.ToString("u"); }
        }

        /// <summary>
        /// Creates a new handler to work with properties within an OpenXML word processing document.
        /// </summary>
        /// <param name="wordprocessingDocument">The document containing the properties to work with.</param>
        public BaseOpenXmlWordprocessingMetadataHandler(WordprocessingDocument wordprocessingDocument)
        {
            m_serverPropertiesPart = wordprocessingDocument.MainDocumentPart.CustomXmlParts
                .GetCustomXmlPartByNamespace(OFFICE_SERVER_PROPERTIES_XML_NAMESPACE);
            m_serverProperties = new XDocumentElementDictionary(XDocument.Load(m_serverPropertiesPart.GetStream()));
        }

        /// <summary>
        /// Sets the SharePoint Server document properties on a document.
        /// The OpenXml document must be saved to commit changes made by this function.
        /// </summary>
        /// <param name="serverProperties">The server properties to set in the document.</param>
        public void SetServerProperties(Dictionary<string, string> serverProperties)
        {
            foreach (var property in serverProperties)
            {
                m_serverProperties[property.Key] = property.Value;
            }

            CommitChanges();
        }

        /// <summary>
        /// Saves server property changes to the documents CustomXmlPart.
        /// Must be called after changing any metadata properties.
        /// </summary>
        private void CommitChanges()
        {
            m_serverProperties.Save(m_serverPropertiesPart.GetStream(FileMode.OpenOrCreate, FileAccess.ReadWrite));
        }
    }
}
