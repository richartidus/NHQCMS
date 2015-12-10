using System.IO;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization;
using Nato.Cms.Domain.Services.DocumentService.Models;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint.ContentTypes.CapabilityTeamTypes;

namespace Nato.Cms.Domain.Services.DocumentService.TemplateCreators
{
    /// <summary>
    /// Class for creating new Change Proposals.
    /// </summary>
    public class ChangeProposalCreator : WordprocessingCreator
    {
        /// <summary>
        /// Model containing additional meta data used in Change Proposals.
        /// </summary>
        private ChangeProposalModel ChangeProposalDocumentModel;

        /// <summary>
        /// ID of the style in Word to use for content in a Change Proposal list.
        /// </summary>
        private const string WORD_STYLE_CP_LIST_PARAGRAPH = "CPListParagraph";

        /// <summary>
        /// Text to use for a section which contains no information in a Change Proposal.
        /// </summary>
        private const string NONE_CONTENT = "None.";

        /// <summary>
        /// Creates a new ChangeProposalCreator.
        /// </summary>
        /// <param name="sharePointContext">Context to use when communicating with SharePoint.</param>
        /// <param name="documentModel">Data to use when creating the Change Proposal.</param>
        public ChangeProposalCreator(ClientContext sharePointContext, ChangeProposalModel documentModel, Revision unpublishedRevision)
            : base(sharePointContext, ChangeProposalContentType.CONTENT_TYPE_ID, unpublishedRevision)
        {
            ChangeProposalDocumentModel = documentModel;
        }

        /// <summary>
        /// Gets a stream containing a generated document as a Word document file.
        /// </summary>
        /// <returns>Stream containing generated Word document file.</returns>
        public override Stream GenerateStream()
        {
            var templateStream = GetTemplate();

            //using (var wordprocessingDocument = WordprocessingDocument.Open(templateStream, true))
            //{
            //    wordprocessingDocument.ChangeDocumentType(WordprocessingDocumentType.Document);

                var metadataSyncFactory = new WordprocessingMetadataSyncFactory(m_unpublishedRevision,
                    templateStream, null);
                var metadataSync = metadataSyncFactory.GetMetadataSyncForDocumentType();
                metadataSync.Sync();

                ////Associated CPs and Movements are not stored as properties and need to be set here.
                //SetContentControlBlockValue(wordprocessingDocument, "AssociatedCPs", GetAssociatedCPsContentBlock(ChangeProposalDocumentModel.MultiDocumentGroup));
                //SetContentControlBlockValue(wordprocessingDocument, "Movements", GetMovementsContentBlock());
                //SetContentControlRunValue(wordprocessingDocument, "CoordinatedImplementationDisplay", GetCoordinatedImplementationContentRun());

                //wordprocessingDocument.MainDocumentPart.Document.Save();
                //wordprocessingDocument.Close();
            //}

            templateStream.Position = 0;
            return templateStream;
        }

        /// <summary>
        /// Gets the content run for the Co-ordinated Implementation section of the Change Proposal.
        /// </summary>
        /// <returns>SdtContentRun containing co-ordinated implementation required / not required.</returns>
        private SdtContentRun GetCoordinatedImplementationContentRun()
        {
            return new SdtContentRun(new Run(new Text(GetCoordinatedImplementationDisplayText())));
        }

        /// <summary>
        /// Gets the string to show on the Change Proposal for Co-ordinated Implementation.
        /// </summary>
        /// <returns>Display text for co-ordinated implementation.</returns>
        private string GetCoordinatedImplementationDisplayText()
        {
            const string CIR_REQUIRED = "Required.";
            const string CIR_NOT_REQUIRED = "Not required.";

            return ChangeProposalDocumentModel.CoordinatedImplementation ? CIR_REQUIRED : CIR_NOT_REQUIRED;
        }

        /// <summary>
        /// Gets the content block for the Movements section of the Change Proposal.
        /// </summary>
        /// <returns>SdtContentBlock containing Movements.</returns>
        private  SdtContentBlock GetMovementsContentBlock()
        {
            return new SdtContentBlock(GetListParagraph(NONE_CONTENT));
        }

        /// <summary>
        /// Gets the content block for the Associated CPs section of the Change Proposal.
        /// </summary>
        /// <param name="multiDocumentGroup">The MultiDocumentGroup the CP belongs to (null for no multi document group).</param>
        /// <returns>SdtContentBlock containing Movements.</returns>
        private  SdtContentBlock GetAssociatedCPsContentBlock(ChangeProposalGroupBase multiDocumentGroup)
        {
            var contentBlock = new SdtContentBlock();

            if (multiDocumentGroup == null || !multiDocumentGroup.ChangeProposals.Any())
            {
                contentBlock.AppendChild(GetListParagraph(NONE_CONTENT));
            }
            else
            {
                foreach (var changeProposal in multiDocumentGroup.ChangeProposals)
                {

                    if (changeProposal.GetPublishedRevisions().Any() && !changeProposal.Equals(ChangeProposalDocumentModel))
                    {
                        contentBlock.AppendChild(GetListParagraph(changeProposal.DocumentNumber));
                    }
                }
            }

            return contentBlock;
        }

        /// <summary>
        /// Gets a paragraph element with the Change Proposal list paragraph styling applied.
        /// </summary>
        /// <param name="content">Text to use in the paragraph.</param>
        /// <returns>Paragraph with styling properties applied to it.</returns>
        private  Paragraph GetListParagraph(string content)
        {
            var paragraph = new Paragraph(new Run(new Text(content)));
            paragraph.PrependChild(new ParagraphProperties(new ParagraphStyleId { Val = WORD_STYLE_CP_LIST_PARAGRAPH }));

            return paragraph;
        }
    }
}
