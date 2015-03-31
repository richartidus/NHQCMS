using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using Microsoft.SharePoint.Client;
using SharePointFile = Microsoft.SharePoint.Client.File;
using Nato.Cms.SharePoint;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Creates new Documents from a template within SharePoint.
    /// </summary>
    public class BaseDocumentCreator : IDocumentCreator
    {
        /// <summary>
        /// The XML namespace that is used within the Office server properties XML document.
        /// </summary>
        protected const string WORD_SERVER_PROPERTIES_XML_NAMESPACE =
            "http://schemas.microsoft.com/office/2006/metadata/properties";

        /// <summary>
        /// File extension for Microsoft Word documents.
        /// </summary>
        private const string WORD_DOCUMENT_EXTENSION = "docx";

        /// <summary>
        /// Content type for a Word document.
        /// </summary>
        public const string WORD_DOCUMENT_CONTENT_TYPE =
            "application/vnd.openxmlformats-officedocument.wordprocessingml.document";

        /// <summary>
        /// The SharePoint context to use for SharePoint operations.
        /// </summary>
        private readonly ClientContext m_sharePointContext;

        /// <summary>
        /// The content type in SharePoint for the new document.
        /// </summary>
        private readonly SharePointContentTypes m_sharePointContentType;

        /// <summary>
        /// Model defining the data the document should be created with.
        /// </summary>
        protected readonly Document m_document;

        /// <summary>
        /// Get a new Document factory.
        /// </summary>
        /// <param name="sharePointContext">The SharePoint context to use in SharePoint operations.</param>
        /// <param name="sharePointContentType">The Content Type of the document within SharePoint.</param>
        /// <param name="document">Data to create the document from.</param>
        public BaseDocumentCreator(ClientContext sharePointContext, SharePointContentTypes sharePointContentType, Document document)
        {
            m_sharePointContext = sharePointContext;
            m_sharePointContentType = sharePointContentType;
            m_document = document;
        }

        /// <summary>
        /// Generates the file name that should be used for this document.
        /// </summary>
        /// <returns></returns>
        public string GenerateFileName()
        {
            return string.Format("{0}.{1}", m_document.DocumentNumber, WORD_DOCUMENT_EXTENSION);
        }

        /// <summary>
        /// Gets a stream containing a generated document as a Word document file.
        /// </summary>
        /// <returns>Stream containing generated Word document file.</returns>
        public virtual Stream GenerateDocumentStream()
        {
            var templateStream = GetTemplate();

            using (var document = WordprocessingDocument.Open(templateStream, true))
            {
                var propertiesPart = GetCustomXmlPartByNamespace(document.MainDocumentPart.CustomXmlParts,
                    WORD_SERVER_PROPERTIES_XML_NAMESPACE);
                var propertiesXDocument = XDocument.Load(propertiesPart.GetStream());

                AddStandardDocumentMetadata(propertiesXDocument);

                propertiesXDocument.Save(propertiesPart.GetStream(FileMode.OpenOrCreate, FileAccess.ReadWrite));

                document.PackageProperties.Title = m_document.Title;

                document.ChangeDocumentType(WordprocessingDocumentType.Document);
                document.MainDocumentPart.Document.Save();
                document.Close();
            }

            templateStream.Position = 0;
            return templateStream;
        }

        protected void AddStandardDocumentMetadata(XDocument propertiesXDocument)
        {
            propertiesXDocument.SetElementValue("Classification", m_document.Classification.Name);
            propertiesXDocument.SetElementValue("Releasability", m_document.Releasability.Name);
            propertiesXDocument.SetElementValue("DocumentDate", string.Format("{0:s}Z", DateTime.Now));
            propertiesXDocument.SetElementValue("DocumentNumber", m_document.DocumentNumber);
            propertiesXDocument.SetElementValue("Meeting",
                m_document.GetRevision(m_document.RevisionNumber).Meeting.Number.ToString());
            propertiesXDocument.SetElementValue("Revision", m_document.RevisionNumber.ToString());
            propertiesXDocument.SetElementValue("Originator", m_document.Originator.Abbreviation);
        }

        /// <summary>
        /// Gets the template file to use from the SharePoint server.
        /// </summary>
        /// <returns>Stream containing Word template file from SharePoint.</returns>
        protected Stream GetTemplate()
        {
            var localStream = new MemoryStream();

            var sharePointStream = SharePointFile.OpenBinaryDirect(m_sharePointContext, GetTemplateRelativeUrl()).Stream;
            sharePointStream.CopyTo(localStream);

            return localStream;
        }

        /// <summary>
        /// Finds an Custom XML Part in an OpenXML document by it's root namespace.
        /// </summary>
        /// <param name="customXmlParts">Collection of CustomXmlPart to search in.</param>
        /// <param name="namespaceUri">The root XML namespace to find.</param>
        /// <returns>Custom XML Part that contains the passed root namespace.</returns>
        /// <exception cref="CustomXmlPartNotFoundException">Thrown if the Custom XML Part cannot be found.</exception>
        protected CustomXmlPart GetCustomXmlPartByNamespace(IEnumerable<CustomXmlPart> customXmlParts, string namespaceUri)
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
        /// Gets the URL to the document template file on the SharePoint server.
        /// </summary>
        /// <returns>Relative URL to the document template file on the SharePoint server.</returns>
        private string GetTemplateRelativeUrl()
        {
            var documentContentType = m_sharePointContext.Web.AvailableContentTypes.GetById(m_sharePointContentType.GetId());
            m_sharePointContext.Load(documentContentType, type => type.DocumentTemplateUrl);
            m_sharePointContext.ExecuteQuery();

            //Substring removes first / to create a relative URL.
            return documentContentType.DocumentTemplateUrl.Substring(1);
        }

        /// <summary>
        /// Closes any opened connections.
        /// </summary>
        public void Dispose()
        {
            m_sharePointContext.Dispose();
        }
    }
}
