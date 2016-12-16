using System;
using System.Collections.Generic;
using System.Linq;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.CapabilityTeam;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.CapabilityTeam
{
    /// <summary>
    /// Updates metadata between a Change Proposal OpenXML Word Processing document and the CMS data store.
    /// </summary>
    internal class ChangeProposalMetadataSync
        : CapabilityTeamMetadataSync<ChangeProposalOpenXmlWordprocessingMetadataHandler>
    {
        /// <summary>
        /// ID of the style in Word to use for content in a Change Proposal list.
        /// </summary>
        private const string WORD_STYLE_CP_LIST_PARAGRAPH = "CPListParagraph";

        /// <summary>
        /// Text to use for a section which contains no information in a Change Proposal.
        /// </summary>
        private const string NONE_CONTENT = "None.";

        /// <summary>
        /// Creates a new metadata sync for Change Proposal documents.
        /// </summary>
        /// <param name="changeProposalRevision">The revision of the .docx document.</param>
        /// <param name="xmlHandler">Handler for the metadata in the .docx document.</param>
        public ChangeProposalMetadataSync(
            Revision changeProposalRevision,
            ChangeProposalOpenXmlWordprocessingMetadataHandler xmlHandler)
            : base(changeProposalRevision, xmlHandler)
        {
        }

        /// <summary>
        /// The Change Proposal model the revision is associated with.
        /// </summary>
        private ChangeProposal ChangeProposal
        {
            get { return Revision.Document as ChangeProposal; }
        }

        /// <summary>
        /// Updates metadata between a Change Proposal OpenXML document and the CMS metadata.
        /// </summary>
        /// <param name="prioritizeCms">Boolean value indicating to prioritize the CMS properties.</param>
        protected override void SyncAdditionalMetadata(bool prioritizeCms = false)
        {
            base.SyncAdditionalMetadata();

            var associatedConfigurationItem = ChangeProposal.ConfigurationItem;

            SyncMetadataProperty(
                associatedConfigurationItem,
                configurationItem => configurationItem.Name,
                openXml => openXml.ConfigurationItemVersion,
                GetMetadataSourcePriority(MetadataSourcePriority.AlwaysCmsDataStoreProperty, prioritizeCms));

            SyncMetadataProperty(
                ChangeProposal,
                changeProposal => changeProposal.CoordinatedImplementationRequired,
                openXml => openXml.CoordinatedImplementation,
                GetMetadataSourcePriority(MetadataSourcePriority.AlwaysCmsDataStoreProperty, prioritizeCms));

            SyncMetadataProperty(
                ChangeProposal,
                changeProposal => changeProposal.NatoEffectiveDate,
                openXml => openXml.NatoEffectiveDate,
                GetMetadataSourcePriority(MetadataSourcePriority.AlwaysCmsDataStoreProperty, prioritizeCms));

            SetContentControlBlockValue(
                OpenXmlWordprocessingMetadataHandler.WordprocessingDocument,
                "AssociatedCPs",
                GetAssociatedCPsContentBlock(ChangeProposal.ChangeProposalGroup));
            SetContentControlBlockValue(
                OpenXmlWordprocessingMetadataHandler.WordprocessingDocument,
                "Movements",
                GetMovementsContentBlock());
            SetContentControlRunValue(
                OpenXmlWordprocessingMetadataHandler.WordprocessingDocument,
                "CoordinatedImplementationDisplay",
                GetCoordinatedImplementationContentRun());

            SetContentControlRunValue(
                OpenXmlWordprocessingMetadataHandler.WordprocessingDocument,
                "TotalPages",
                GetTotalPagesContentBlock());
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

            return ChangeProposal.CoordinatedImplementationRequired ? CIR_REQUIRED : CIR_NOT_REQUIRED;
        }

        /// <summary>
        /// Gets the content block for the Movements section of the Change Proposal.
        /// </summary>
        /// <returns>SdtContentBlock containing Movements.</returns>
        private SdtContentBlock GetMovementsContentBlock()
        {
            var lines = WriteMovementsContentBlockLines();

            if (lines != null)
            {
                var contentBlock = new SdtContentBlock();

                foreach (var line in lines)
                {
                    contentBlock.AppendChild(GetListParagraph(line));
                }

                return contentBlock;
            }
            else
            {
                return new SdtContentBlock(GetListParagraph(NONE_CONTENT));
            }
        }

        private IEnumerable<string> WriteMovementsContentBlockLines()
        {
            var lines = default(IEnumerable<string>);

            try
            {
                var contentBlockWriter = new RecordOfMovementAndRevisionsDataBlockWriter();
                lines = contentBlockWriter.WriteDataBlock(ChangeProposal);
            }
            catch (Exception)
            {
                // silent fail for time being
            }

            return lines;
        }

        /// <summary>
        /// Gets the content block for the Associated CPs section of the Change Proposal.
        /// </summary>
        /// <param name="multiDocumentGroup">The MultiDocumentGroup the CP belongs to (null for no multi document group).</param>
        /// <returns>SdtContentBlock containing Movements.</returns>
        private SdtContentBlock GetAssociatedCPsContentBlock(ChangeProposalGroupBase multiDocumentGroup)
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
                    if (changeProposal.GetPublishedRevisions().Any() && !changeProposal.Equals(ChangeProposal))
                    {
                        contentBlock.AppendChild(GetListParagraph(changeProposal.DocumentNumber));
                    }
                }
            }

            return contentBlock;
        }

        /// <summary>
        /// Gets the content block for the Associated CPs section of the Change Proposal.
        /// </summary>
        /// <returns>SdtContentBlock containing Movements.</returns>
        private SdtContentRun GetTotalPagesContentBlock()
        {
            return new SdtContentRun(new Run(new Text(
                OpenXmlWordprocessingMetadataHandler.WordprocessingDocument.ExtendedFilePropertiesPart.Properties.Pages.Text)));
        }

        /// <summary>
        /// Gets a paragraph element with the Change Proposal list paragraph styling applied.
        /// </summary>
        /// <param name="content">Text to use in the paragraph.</param>
        /// <returns>Paragraph with styling properties applied to it.</returns>
        private Paragraph GetListParagraph(string content)
        {
            var paragraph = new Paragraph(new Run(new Text(content)));
            paragraph.PrependChild(new ParagraphProperties(new ParagraphStyleId { Val = WORD_STYLE_CP_LIST_PARAGRAPH }));

            return paragraph;
        }
    }
}
