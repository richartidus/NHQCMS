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

    }
}
