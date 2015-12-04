using System;
using Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers.CapabilityTeamDocumentMappers;
using Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers.DgwmDocumentMappers;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint.ContentTypes.CapabilityTeamTypes;
using Nato.Cms.SharePoint.ContentTypes.DgwmTypes;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers
{
    /// <summary>
    /// Factory class that gets the correct SharePoint metadata mapper for a document type.
    /// </summary>
    static class SharePointMetadataMapperFactory
    {
        /// <summary>
        /// Returns the required mapper for the type of document.
        /// </summary>
        /// <param name="type">The type of document that is stored in SharePoint.</param>
        /// <param name="sharePointFile">The file to update the metadata of in SharePoint.</param>
        /// <returns>Relevant mapper to update metadata of the document type.</returns>
        public static ISharePointMetadataMapper GetMapperForDocumentType(Document document, File sharePointFile)
        {
            if (document == null)
            {
                throw new NullReferenceException(
                    "Document associated with the revision could not be cast to an Ac322Document type.");
            }

            var mapper = default(ISharePointMetadataMapper);

            switch (document.Type.Name)
            {
                case "Working Paper":
                    mapper = new PaperMetadataMapper<WorkingPaperContentType>(
                        new WorkingPaperContentType(sharePointFile));
                    break;
                case "Information Paper":
                    mapper = new PaperMetadataMapper<InformationPaperContentType>(
                        new InformationPaperContentType(sharePointFile));
                    break;
                case "Comment Sheet":
                    mapper = new PaperMetadataMapper<CommentSheetContentType>(
                        new CommentSheetContentType(sharePointFile));
                    break;
                case "Document":
                    mapper = new PaperMetadataMapper<DocumentPaperContentType>(
                        new DocumentPaperContentType(sharePointFile));
                    break;
                case "Note":
                    mapper = new PaperMetadataMapper<NoteDocumentContentType>(
                        new NoteDocumentContentType(sharePointFile));
                    break;
                case "Presentation":
                    mapper = new PaperMetadataMapper<PresentationContentType>(
                        new PresentationContentType(sharePointFile));
                    break;
                case "Change Proposal":
                    mapper = new ChangeProposalMetadataMapper(sharePointFile);
                    break;
                case "AC/322":
                    mapper = Ac322SharePointMetadataMapperFactory.GetMapperforAc322Document(document,sharePointFile);
                    break;
                case "Action Sheet":
                    mapper = new ActionSheetMetadataMapper(sharePointFile);
                    break;
                case "MCM":
                    mapper = new McmDocumentMetadataMapper(sharePointFile);
                    break;
                case "IMSWM":
                    mapper = new ImswmDocumentMetadataMapper(sharePointFile);
                    break;
                case "IMSM":
                    mapper = new ImsmDocumentMetadataMapper(sharePointFile);
                    break;
                case "NHQC3S":
                    mapper = new Nhqc3sDocumentMetadataMapper(sharePointFile);
                    break;
                case "IMSTAM":
                    mapper = new ImstamDocumentMetadataMapper(sharePointFile);
                    break;
                default:
                    throw new NotImplementedException(string.Format(
                        "A SharePoint metadata mapper for document type '{0}' is not implemented.", document.Type.Name));
            }

            return mapper;
        }
    }
}
