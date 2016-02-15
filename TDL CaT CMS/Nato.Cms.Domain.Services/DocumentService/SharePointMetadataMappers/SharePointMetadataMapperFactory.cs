using System;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization;
using Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers.CapabilityTeamDocumentMappers;
using Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers.DgwmDocumentMappers;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint.ContentTypes.CapabilityTeamTypes;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers
{
    /// <summary>
    /// Factory class that gets the correct SharePoint metadata mapper for a document type.
    /// </summary>
    internal static class SharePointMetadataMapperFactory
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
                case "Working Paper":
                    mapper = new PaperMetadataMapper<WorkingPaperContentType>(
                        revision, 
                        new WorkingPaperContentType(sharePointFile));
                    break;
                case "Information Paper":
                    mapper = new PaperMetadataMapper<InformationPaperContentType>(
                        revision, 
                        new InformationPaperContentType(sharePointFile));
                    break;
                case "Comment Sheet":
                    mapper = new PaperMetadataMapper<CommentSheetContentType>(
                        revision, 
                        new CommentSheetContentType(sharePointFile));
                    break;
                case "Document":
                    mapper = new PaperMetadataMapper<DocumentPaperContentType>(
                        revision, 
                        new DocumentPaperContentType(sharePointFile));
                    break;
                case "Note":
                    mapper = new PaperMetadataMapper<NoteDocumentContentType>(
                        revision, 
                        new NoteDocumentContentType(sharePointFile));
                    break;
                case "Presentation":
                    mapper = new PaperMetadataMapper<PresentationContentType>(
                        revision, 
                        new PresentationContentType(sharePointFile));
                    break;
                case "Change Proposal":
                    mapper = new ChangeProposalMetadataMapper(revision, sharePointFile);
                    break;
                case "AC/322":
                    mapper = Ac322SharePointMetadataMapperFactory.GetMapperforAc322Document(revision, sharePointFile);
                    break;
                case "Action Sheet":
                    mapper = new ActionSheetMetadataMapper(revision, sharePointFile);
                    break;
                case "MCM":
                    mapper = new McmDocumentMetadataMapper(revision, sharePointFile);
                    break;
                case "IMSWM":
                    mapper = new ImswmDocumentMetadataMapper(revision, sharePointFile);
                    break;
                case "IMSM":
                    mapper = new ImsmDocumentMetadataMapper(revision, sharePointFile);
                    break;
                case "NHQC3S":
                    mapper = new Nhqc3sDocumentMetadataMapper(revision, sharePointFile);
                    break;
                case "IMSTAM":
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
