using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;
using Nato.Cms.Domain.Services.DocumentService.Extensions;
using Nato.Cms.Models.Domain;
using SharePointFile = Microsoft.SharePoint.Client.File;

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
        private const string WORD_SERVER_PROPERTIES_XML_NAMESPACE =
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
        private readonly string m_sharePointContentTypeId;

        /// <summary>
        /// Model defining the data the document should be created with.
        /// </summary>
        protected readonly Models.Domain.Document m_document;

        /// <summary>
        /// Get a new Document factory.
        /// </summary>
        /// <param name="sharePointContext">The SharePoint context to use in SharePoint operations.</param>
        /// <param name="sharePointContentTypeId">The Content Type of the document within SharePoint.</param>
        /// <param name="document">Data to create the document from.</param>
        public BaseDocumentCreator(ClientContext sharePointContext, string sharePointContentTypeId, Models.Domain.Document document)
        {
            m_sharePointContext = sharePointContext;
            m_sharePointContentTypeId = sharePointContentTypeId;
            m_document = document;
        }

        /// <summary>
        /// Generates the file name that should be used for this document.
        /// </summary>
        /// <returns>Filename name based on the document number from the model.</returns>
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
                SetServerDocumentProperties(document, GetBaseProperties());

                document.PackageProperties.Title = m_document.Title;

                document.ChangeDocumentType(WordprocessingDocumentType.Document);
                document.MainDocumentPart.Document.Save();
                document.Close();
            }

            templateStream.Position = 0;
            return templateStream;
        }

        /// <summary>
        /// Gets the base document properties shared by all documents in the CMS.
        /// </summary>
        /// <returns>Key pair values of the base server properties set from the model.</returns>
        protected Dictionary<string, string> GetBaseProperties()
        {
            var properties = new Dictionary<string, string>();

            if (m_document is CapabilityTeamDocument)
            {
                properties.Add("Classification", m_document.Classification.Name);
                properties.Add("DocumentDate", string.Format("{0:s}Z", DateTime.UtcNow));
                properties.Add("DocumentNumber", m_document.DocumentNumber);
                properties.Add("Meeting", m_document.GetRevision(m_document.RevisionNumber).Meeting.Number.ToString());
                properties.Add("Revision", m_document.RevisionNumber.ToString());
                properties.Add("Originator", m_document.Originator.Abbreviation);

                if (!string.Equals(m_document.Releasability.DisplayName, Releasability.NONE_RELEASABILITY_NAME, StringComparison.OrdinalIgnoreCase))
                {
                    properties.Add("Releasability", string.Format("Releasable to {0}", m_document.Releasability.DisplayName));
                }
            }
            else if (m_document is ImsDocument)
            {
                properties.Add("Classification", m_document.Classification.Name);
                properties.Add("DocumentDate", string.Format("{0:s}Z", DateTime.UtcNow));

                if (!string.Equals(m_document.Releasability.DisplayName, Releasability.NONE_RELEASABILITY_NAME, StringComparison.OrdinalIgnoreCase))
                {
                    properties.Add("Releasability", string.Format("Releasable to {0}", m_document.Releasability.DisplayName));
                }
            }

            return properties;
        }

        /// <summary>
        /// Sets the SharePoint Server document properties on a document.
        /// Document must be saved to commit changes made by this function.
        /// </summary>
        /// <param name="document">The document to set the properties on.</param>
        /// <param name="properties">The properties to set in the document.</param>
        protected static void SetServerDocumentProperties(WordprocessingDocument document, Dictionary<string, string> properties)
        {
            var propertiesPart = GetCustomXmlPartByNamespace(document.MainDocumentPart.CustomXmlParts,
                WORD_SERVER_PROPERTIES_XML_NAMESPACE);
            var propertiesXDocument = XDocument.Load(propertiesPart.GetStream());

            foreach (var property in properties)
            {
                propertiesXDocument.SetElementValue(property.Key, property.Value);
            }

            propertiesXDocument.Save(propertiesPart.GetStream(FileMode.OpenOrCreate, FileAccess.ReadWrite));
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
        /// Gets the URL to the document template file on the SharePoint server.
        /// </summary>
        /// <returns>Relative URL to the document template file on the SharePoint server.</returns>
        private string GetTemplateRelativeUrl()
        {
            var documentContentType = m_sharePointContext.Web.AvailableContentTypes.GetById(m_sharePointContentTypeId);
            m_sharePointContext.Load(documentContentType, type => type.DocumentTemplateUrl);
            m_sharePointContext.ExecuteQuery();

            //Substring removes first '/' to create a relative URL.
            return documentContentType.DocumentTemplateUrl.Substring(1);
        }

        /// <summary>
        /// Sets the value of a content control in a document. Also removes any placeholders from the control.
        /// </summary>
        /// <param name="document">The document containing the content control to change.</param>
        /// <param name="controlTag">The Tag property of the content control to change.</param>
        /// <param name="newContent">The new SdtContentBlock to use for the content control.</param>
        protected static void SetContentControlBlockValue(WordprocessingDocument document, string controlTag, SdtContentBlock newContent)
        {
            var sdtBlocks = document.MainDocumentPart.Document.Descendants<SdtBlock>();
            var controlBlock = sdtBlocks.First(block => block.SdtProperties.GetFirstChild<Tag>().Val.Value == controlTag);

            controlBlock.SdtContentBlock = newContent;
            RemovePlaceholders(controlBlock);
        }

        /// <summary>
        /// Sets the value of a content control in a document. Also removes any placeholders from the control.
        /// </summary>
        /// <param name="document">The document containing the content control to change.</param>
        /// <param name="controlTag">The Tag property of the content control to change.</param>
        /// <param name="newContent">The new SdtContentRun to use for the content control.</param>
        protected static void SetContentControlRunValue(WordprocessingDocument document, string controlTag, SdtContentRun newContent)
        {
            var sdtRuns = document.MainDocumentPart.Document.Descendants<SdtRun>();
            var controlRun = sdtRuns.First(run => run.SdtProperties.GetFirstChild<Tag>().Val.Value == controlTag);

            controlRun.SdtContentRun = newContent;
            RemovePlaceholders(controlRun);
        }

        /// <summary>
        /// Removes any ShowingPlaceholder elements from the passed element or it's descendants.
        /// </summary>
        /// <param name="element">The element to remove w:showingPlcHdr tags from.</param>
        private static void RemovePlaceholders(OpenXmlElement element)
        {
            var placeholderElements = element.Descendants<ShowingPlaceholder>();
            foreach (var placeholderElement in placeholderElements)
            {
                placeholderElement.Remove();
            }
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
