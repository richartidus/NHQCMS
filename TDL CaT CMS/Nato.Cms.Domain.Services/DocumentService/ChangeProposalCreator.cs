using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.SharePoint.Client;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Class for creating new Change Proposals.
    /// </summary>
    public class ChangeProposalCreator : BaseDocumentCreator
    {
        /// <summary>
        /// Model containing additional meta data used in Change Proposals.
        /// </summary>
        private readonly ChangeProposal m_changeProposalDocument;

        /// <summary>
        /// Creates a new ChangeProposalCreator.
        /// </summary>
        /// <param name="sharePointContext">Context to use when communicating with SharePoint.</param>
        /// <param name="document">Data to use when creating the Change Proposal.</param>
        public ChangeProposalCreator(ClientContext sharePointContext, ChangeProposal document)
            : base(sharePointContext, SharePointContentTypes.CHANGE_PROPOSAL, document)
        {
            m_changeProposalDocument = document;
        }

        /// <summary>
        /// Gets a stream containing a generated document as a Word document file.
        /// </summary>
        /// <returns>Stream containing generated Word document file.</returns>
        public override Stream GenerateDocumentStream()
        {
            //var templateStream = GetTemplate();

            //using (var document = WordprocessingDocument.Open(templateStream, true))
            //{
            //    document.ChangeDocumentType(WordprocessingDocumentType.Document);

            //    var propertiesPart = GetCustomXmlPartByNamespace(document.MainDocumentPart.CustomXmlParts,
            //        WORD_SERVER_PROPERTIES_XML_NAMESPACE);
            //    var propertiesXDocument = XDocument.Load(propertiesPart.GetStream());

            //    propertiesXDocument.SetElementValue("Classification", m_document.Classification.Name);
            //    propertiesXDocument.SetElementValue("Releasability", m_document.Releasability.Name);
            //    propertiesXDocument.SetElementValue("DocumentDate", string.Format("{0:s}Z", m_document.DocumentDate));
            //    propertiesXDocument.SetElementValue("DocumentNumber", m_document.DocumentNumber);
            //    propertiesXDocument.SetElementValue("Meeting", m_document.Meeting.Number.ToString());
            //    propertiesXDocument.SetElementValue("Revision", m_document.Revision.ToString());
            //    propertiesXDocument.SetElementValue("Originator", m_document.Originator.Abbreviation);

            //    propertiesXDocument.SetElementValue("ConfigurationItem", m_changeProposalDocument.ConfigurationItem.Name);
            //    propertiesXDocument.SetElementValue("DocumentGroup", m_changeProposalDocument.Group.DocumentPrefix);
            //    propertiesXDocument.SetElementValue("CoordinatedImplementation", m_changeProposalDocument.CoordinatedImplementation.ToString().ToLower());
                
            //    propertiesXDocument.Save(propertiesPart.GetStream(FileMode.OpenOrCreate, FileAccess.ReadWrite));

            //    document.PackageProperties.Title = m_document.Title;

            //    SetContentControlValue(document, "Movements", "None.");
            //    SetContentControlValue(document, "AssociatedCPs", GetAssociatedCPsContentBlock(m_changeProposalDocument.MultiDocumentGroup));

            //    document.MainDocumentPart.Document.Save();
            //    document.Close();
            //}

            //templateStream.Position = 0;
            //return templateStream;
            throw new NotImplementedException();
        }

        private SdtContentBlock GetAssociatedCPsContentBlock(MultiDocumentGroup multiDocumentGroup)
        {
            var contentBlock = new SdtContentBlock();

            if (multiDocumentGroup == null || !multiDocumentGroup.ChangeProposals.Any())
            {
                var paragraph = new Paragraph(new Run(new Text("None.")));
                paragraph.PrependChild(new ParagraphProperties(new ParagraphStyleId { Val = "CPListParagraph" }));

                contentBlock.AppendChild(paragraph);
            }
            else
            {
                foreach (var changeProposal in multiDocumentGroup.ChangeProposals)
                {
                    var paragraph = new Paragraph(new Run(new Text(changeProposal.DocumentNumber)));
                    paragraph.PrependChild(new ParagraphProperties(new ParagraphStyleId { Val = "CPListParagraph" }));
                    
                    contentBlock.AppendChild(paragraph);
                }
            }

            return contentBlock;
        }

        /// <summary>
        /// Sets the value of a content control in a document. Also removes any placeholders from the control.
        /// </summary>
        /// <param name="document">The document containing the content control to change.</param>
        /// <param name="controlTag">The Tag property of the content control to change.</param>
        /// <param name="value">The new value of the content control.</param>
        private static void SetContentControlValue(WordprocessingDocument document, string controlTag, string value)
        {
            var sdtBlocks = document.MainDocumentPart.Document.Descendants<SdtBlock>();
            var controlBlock = sdtBlocks.First(block => block.SdtProperties.GetFirstChild<Tag>().Val.Value == controlTag);

            SetTextElements(controlBlock, value);
            RemovePlaceholders(controlBlock);
        }

        /// <summary>
        /// Sets the value of a content control in a document. Also removes any placeholders from the control.
        /// </summary>
        /// <param name="document">The document containing the content control to change.</param>
        /// <param name="controlTag">The Tag property of the content control to change.</param>
        /// <param name="newContent">The new SdtContentBlock to use for the content control.</param>
        private static void SetContentControlValue(WordprocessingDocument document, string controlTag, SdtContentBlock newContent)
        {
            var sdtBlocks = document.MainDocumentPart.Document.Descendants<SdtBlock>();
            var controlBlock = sdtBlocks.First(block => block.SdtProperties.GetFirstChild<Tag>().Val.Value == controlTag);

            controlBlock.SdtContentBlock = newContent;
            RemovePlaceholders(controlBlock);
        }

        /// <summary>
        /// Removes any ShowingPlaceholder elements from the passed element or it's descendants..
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
        /// Sets the content of any Text elements within the passed element or it's descendants.
        /// </summary>
        /// <param name="element">The element containing Text elements to replace.</param>
        /// <param name="newText">The text to place in the Text elements.</param>
        private static void SetTextElements(OpenXmlElement element, string newText)
        {
            var textElements = element.Descendants<Text>();
            foreach (var textElement in textElements)
            {
                textElement.Text = newText;
            }
        }
    }
}
