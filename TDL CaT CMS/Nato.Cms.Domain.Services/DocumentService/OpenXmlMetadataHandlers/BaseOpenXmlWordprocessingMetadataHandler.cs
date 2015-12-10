using System;
using System.IO;
using System.Xml.Linq;
using DocumentFormat.OpenXml.Packaging;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Services.DocumentService.Extensions;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers
{
    /// <summary>
    /// Class for working with metadata in an OpenXmlWordprocessing object.
    /// Also contains base properties used by all documents.
    /// </summary>
    public class BaseOpenXmlWordprocessingMetadataHandler
    {
        /// <summary>
        /// The XML namespace that is used within the Office server properties XML document.
        /// </summary>
        private const string OFFICE_SERVER_PROPERTIES_XML_NAMESPACE =
            "http://schemas.microsoft.com/office/2006/metadata/properties";

        /// <summary>
        /// The OpenXML document containing the metadata to update.
        /// </summary>
        private readonly WordprocessingDocument m_wordprocessingDocument;

        /// <summary>
        /// The XmlPart of the document containing the server properties.
        /// </summary>
        private readonly CustomXmlPart m_serverPropertiesPart;

        /// <summary>
        /// The server properties of the document.
        /// </summary>
        protected readonly XDocumentElementDictionary ServerProperties;

        private Stream m_documentStream;

        private File m_sharePointFile;

        /// <summary>
        /// The title of the documents.
        /// </summary>
        /// <remarks>
        /// Title is not a server property.
        /// It is a core property of OpenXML and is accessed differently to server properties.
        /// </remarks>
        public string Title
        {
            get { return m_wordprocessingDocument.PackageProperties.Title.GetWhitespaceAsNull(); }
            set { m_wordprocessingDocument.PackageProperties.Title = value; }
        }

        /// <summary>
        /// The Releasability server property of the document.
        /// </summary>
        public string Releasability
        {
            get { return ServerProperties["Releasability"]; }
            set { ServerProperties["Releasability"] = value; }
        }

        /// <summary>
        /// The Classification server property of the document.
        /// </summary>
        public string Classification
        {
            get { return ServerProperties["Classification"]; }
            set { ServerProperties["Classification"] = value; }
        }

        /// <summary>
        /// The DocumentDate server property of the document.
        /// </summary>
        public DateTime DocumentDate
        {
            get { return DateTime.Parse(ServerProperties["DocumentDate"]); }
            set { ServerProperties["DocumentDate"] = value.ToString("s") + "Z"; }
        }

        /// <summary>
        /// Creates a new handler to work with properties within an OpenXML word processing document.
        /// </summary>
        /// <param name="wordprocessingDocument">The document containing the properties to work with.</param>
        public BaseOpenXmlWordprocessingMetadataHandler(Stream stream, File file)
        {
            m_documentStream = stream;
            m_sharePointFile = file;
            m_wordprocessingDocument = WordprocessingDocument.Open(stream, true);
            m_serverPropertiesPart = m_wordprocessingDocument.MainDocumentPart.CustomXmlParts
                .GetCustomXmlPartByNamespace(OFFICE_SERVER_PROPERTIES_XML_NAMESPACE);

            ServerProperties = new XDocumentElementDictionary(XDocument.Load(m_serverPropertiesPart.GetStream()));
        }

        /// <summary>
        /// Saves server property changes to the documents CustomXmlPart.
        /// Must be called after changing any metadata properties.
        /// </summary>
        public void CommitChanges()
        {
            ServerProperties.Save(m_serverPropertiesPart.GetStream(FileMode.OpenOrCreate, FileAccess.ReadWrite));
            m_wordprocessingDocument.Close();

            if (m_sharePointFile != null)
            {
                m_documentStream.Position = 0;
                var fileSaveInformation = new FileSaveBinaryInformation { ContentStream = m_documentStream };
                m_sharePointFile.SaveBinary(fileSaveInformation);
                m_sharePointFile.Context.ExecuteQuery();
            }
        }
    }
}
