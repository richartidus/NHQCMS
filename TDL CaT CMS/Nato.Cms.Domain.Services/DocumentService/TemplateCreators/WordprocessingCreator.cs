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
using Document = Nato.Cms.Models.Domain.Document;

namespace Nato.Cms.Domain.Services.DocumentService.TemplateCreators
{
    /// <summary>
    /// Creates new Documents from a template within SharePoint.
    /// </summary>
    public class WordprocessingCreator : TemplateCreatorBase
    {
        /// <summary>
        /// The XML namespace that is used within the Office server properties XML document.
        /// </summary>
        private const string WORD_SERVER_PROPERTIES_XML_NAMESPACE =
            "http://schemas.microsoft.com/office/2006/metadata/properties";

        /// <summary>
        /// File extension for OpenXML word processing files.
        /// </summary>
        private const string WORD_DOCUMENT_EXTENSION = "docx";

        /// <summary>
        /// The file extension to use in file names of generated streams.
        /// </summary>
        protected override string FileExtension
        {
            get { return WORD_DOCUMENT_EXTENSION; }
        }

        /// <summary>
        /// Gets a stream containing a generated document as a Word document file.
        /// </summary>
        /// <returns>Stream containing generated Word document file.</returns>
        public override Stream GenerateStream()
        {
            var templateStream = GetTemplate();

            using (var document = WordprocessingDocument.Open(templateStream, true))
            {
                SetServerDocumentProperties(document, GetBaseProperties());

                document.PackageProperties.Title = Document.Title;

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

            if (Document is CapabilityTeamDocument)
            {
                properties.Add("Classification", Document.Classification.Name);
                properties.Add("DocumentDate", string.Format("{0:s}Z", DateTime.UtcNow));
                properties.Add("DocumentNumber", Document.DocumentNumber);
                properties.Add("Meeting", Document.GetRevision(Document.RevisionNumber).Meeting.Number.ToString());
                properties.Add("Revision", Document.RevisionNumber.ToString());
                properties.Add("Originator", Document.Originator.Abbreviation);

                if (!string.Equals(Document.Releasability.DisplayName, Releasability.NONE_RELEASABILITY_NAME, StringComparison.OrdinalIgnoreCase))
                {
                    properties.Add("Releasability", string.Format("Releasable to {0}", Document.Releasability.DisplayName));
                }
            }
            else if (Document is ImsDocument)
            {
                properties.Add("Classification", Document.Classification.Name);
                properties.Add("DocumentDate", string.Format("{0:s}Z", DateTime.UtcNow));

                if (!string.Equals(Document.Releasability.DisplayName, Releasability.NONE_RELEASABILITY_NAME, StringComparison.OrdinalIgnoreCase))
                {
                    properties.Add("Releasability", string.Format("Releasable to {0}", Document.Releasability.DisplayName));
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
        /// Get a new Document factory.
        /// </summary>
        /// <param name="sharePointContext">The SharePoint context to use in SharePoint operations.</param>
        /// <param name="sharePointContentTypeId">The Content Type of the document within SharePoint.</param>
        /// <param name="document">Data to create the document from.</param>
        public WordprocessingCreator(ClientContext sharePointContext, string sharePointContentTypeId, Document document)
            : base(sharePointContext, sharePointContentTypeId, document) { }
    }
}
