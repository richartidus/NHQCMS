using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.WordprocessingMetadataSync;
using Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers.CapabilityTeamDocumentMappers;
using Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers.DgwmDocumentMappers;
using Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers.GeneralDocumentMappers;
using Nato.Cms.SharePoint.ContentTypes.CapabilityTeamTypes;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers
{
    /// <summary>
    /// Factory class that gets the correct SharePoint metadata mapper for a document type.
    /// </summary>
    public static class SharePointMetadataMapperFactory
    {
        /// <summary>
        /// Returns the required mapper for the type of document.
        /// </summary>
        /// <param name="revision">The revision that is stored in SharePoint.</param>
        /// <param name="sharePointFile">The file to update the metadata of in SharePoint.</param>
        /// <returns>Relevant mapper to update metadata of the document type.</returns>
        public static IMetadataSync GetMapperForDocumentType(Revision revision, File sharePointFile)
        {
            var mapper = default(IMetadataSync);

            switch (revision.Document.Type.Name)
            {
                case DocumentTypeRepository.WorkingPaper:
                    mapper = new PaperMetadataMapper<WorkingPaperContentType>(
                        revision,
                        new WorkingPaperContentType(sharePointFile));
                    break;
                case DocumentTypeRepository.InformationPaper:
                    mapper = new PaperMetadataMapper<InformationPaperContentType>(
                        revision,
                        new InformationPaperContentType(sharePointFile));
                    break;
                case DocumentTypeRepository.CommentSheet:
                    mapper = new PaperMetadataMapper<CommentSheetContentType>(
                        revision,
                        new CommentSheetContentType(sharePointFile));
                    break;
                case DocumentTypeRepository.GeneralDocument:
                    mapper = new GeneralDocumentMapper(
                        revision,
                        new GeneralDocumentContentType(sharePointFile));
                    break;
                case DocumentTypeRepository.Presentation:
                    mapper = new PaperMetadataMapper<PresentationContentType>(
                        revision,
                        new PresentationContentType(sharePointFile));
                    break;
                case DocumentTypeRepository.ChangeProposal:
                    mapper = new ChangeProposalMetadataMapper(revision, sharePointFile);
                    break;
                case DocumentTypeRepository.Ac322Document:
                    mapper = Ac322SharePointMetadataMapperFactory.GetMapperforAc322Document(revision, sharePointFile);
                    break;
                case DocumentTypeRepository.ActionSheet:
                    mapper = new ActionSheetMetadataMapper(revision, sharePointFile);
                    break;
                case DocumentTypeRepository.McmDocument:
                    mapper = new McmDocumentMetadataMapper(revision, sharePointFile);
                    break;
                case DocumentTypeRepository.ImswmDocument:
                    mapper = new ImswmDocumentMetadataMapper(revision, sharePointFile);
                    break;
                case DocumentTypeRepository.ImsmDocument:
                    mapper = new ImsmDocumentMetadataMapper(revision, sharePointFile);
                    break;
                case DocumentTypeRepository.Nhqc3sDocument:
                    mapper = new Nhqc3sDocumentMetadataMapper(revision, sharePointFile);
                    break;
                case DocumentTypeRepository.ImstamDocument:
                    mapper = new ImstamDocumentMetadataMapper(revision, sharePointFile);
                    break;
                default:
                    throw new NotImplementedException(
                        string.Format(
                            "A SharePoint metadata mapper for document type '{0}' is not implemented.",
                            revision.Document.Type.Name));
            }

            return mapper;
        }
    }
}
