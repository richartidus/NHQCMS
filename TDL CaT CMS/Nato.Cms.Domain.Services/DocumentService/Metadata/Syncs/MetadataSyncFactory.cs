using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Adapters;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Handlers.DgwmRevision;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Handlers.DocumentRevision;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Syncs.DgwmRevision;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Syncs.DocumentRevision;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Syncs
{
    /// <summary>
    /// Factory to get the correct <see cref="IMetadataSync"/> for a document.
    /// </summary>
    public class MetadataSyncFactory
    {
        /// <summary>
        /// The revision containing metadata to update.
        /// </summary>
        private readonly Revision _revision;

        /// <summary>
        /// Adapter to use to work with metadata.
        /// </summary>
        private readonly IMetadataAdapter _metadataAdapter;

        /// <summary>
        /// Initializes a new instance of the <see cref="MetadataSyncFactory"/> class.
        /// </summary>
        /// <param name="revision">The revision containing metadata to update.</param>
        /// <param name="metadataAdapter">Adapter to use to work with metadata.</param>
        public MetadataSyncFactory(Revision revision, IMetadataAdapter metadataAdapter)
        {
            _revision = revision;
            _metadataAdapter = metadataAdapter;
        }

        /// <summary>
        /// Gets the metadata sync for the revision this factory was created with.
        /// </summary>
        /// <returns>Created metadata sync for the revision of this factory.</returns>
        public IMetadataSync GetMetadataSync()
        {
            var metadataSync = default(IMetadataSync);

            if (_revision.Document is CapabilityTeamDocument || _revision.Document is GeneralDocument)
            {
                metadataSync = GetCapabilityTeamMetadataSync();
            }
            else if (_revision.Document is ImsDocument)
            {
                metadataSync = GetImsMetadataSync();
            }
            else
            {
                throw new NotImplementedException("Document type does not have a MetadataSync class implemented.");
            }

            return metadataSync;
        }

        /// <summary>
        /// Gets the metadata sync for a IMS document.
        /// </summary>
        /// <returns>The correct metadata sync for the document in the factory.</returns>
        private IMetadataSync GetImsMetadataSync()
        {
            var imsMetadataSync = default(IMetadataSync);

            if (_revision.Document is Ac322Document)
            {
                imsMetadataSync = GetAc322MetadataSync();
            }
            else if (_revision.Document is ImstamDocument)
            {
                imsMetadataSync = new ImstamDocumentSync(
                    _revision,
                    new ImstamDocumentMetadata(_metadataAdapter));
            }
            else if (_revision.Document is Nhqc3sDocument)
            {
                imsMetadataSync = new Nhqc3sDocumentSync(
                    _revision,
                    new Nhqc3sDocumentMetadata(_metadataAdapter));
            }
            else if (_revision.Document is ImswmDocument)
            {
                imsMetadataSync = new ImswmDocumentSync(
                    _revision,
                    new ImswmDocumentMetadata(_metadataAdapter));
            }
            else if (_revision.Document is ImsmDocument)
            {
                imsMetadataSync = new ImsmDocumentSync(
                    _revision,
                    new ImsmDocumentMetadata(_metadataAdapter));
            }
            else if (_revision.Document is McmDocument)
            {
                imsMetadataSync = new McmDocumentSync(
                    _revision,
                    new McmDocumentMetadata(_metadataAdapter));
            }
            else
            {
                throw new NotImplementedException(
                    "IMS document type does not have a MetadataSync class implemented.");
            }

            return imsMetadataSync;
        }

        /// <summary>
        /// Gets the metadata sync for an AC/322 document.
        /// </summary>
        /// <returns>The correct metadata sync for the document in the factory.</returns>
        private IMetadataSync GetAc322MetadataSync()
        {
            var ac322MetadataSync = default(IMetadataSync);

            var ac322Document = _revision.Document as Ac322Document;
            if (ac322Document == null)
            {
                throw new InvalidCastException("Document is not an AC/322 document.");
            }

            if (ac322Document.SubType == Ac322DocumentSubType.ActionSheet)
            {
                ac322MetadataSync = new ActionSheetSync(
                    _revision,
                    new ActionSheetMetadata(_metadataAdapter));
            }
            else
            {
                ac322MetadataSync = new Ac322DocumentSync(
                    _revision,
                    new Ac322DocumentMetadata(_metadataAdapter));
            }

            return ac322MetadataSync;
        }

        /// <summary>
        /// Gets the metadata sync for a CapabilityTeam document.
        /// </summary>
        /// <returns>The correct metadata sync for the document in the factory.</returns>
        private IMetadataSync GetCapabilityTeamMetadataSync()
        {
            var capabilityTeamMetadataSync = default(IMetadataSync);

            if (_revision.Document is ChangeProposal)
            {
                capabilityTeamMetadataSync = new ChangeProposalSync(
                    _revision,
                    new ChangeProposalMetadata(_metadataAdapter));
            }
            else if (_revision.Document is CommentSheet)
            {
                capabilityTeamMetadataSync = new CommentSheetSync
                    <CommentSheetMetadata>(
                    _revision,
                    new CommentSheetMetadata(_metadataAdapter));
            }
            else if (_revision.Document is CapabilityTeamDocument)
            {
                switch (_revision.Document.PaperType)
                {
                    case PaperType.WorkingPaper:
                        capabilityTeamMetadataSync = new WorkingPaperSync(
                            _revision,
                            new WorkingPaperMetadata(_metadataAdapter));
                        break;
                    case PaperType.InformationPaper:
                        capabilityTeamMetadataSync = new InformationPaperSync(
                            _revision,
                            new InformationPaperMetadata(_metadataAdapter));
                        break;
                    default:
                        capabilityTeamMetadataSync = new DocumentRevisionSync
                            <DocumentRevisionMetadata>(
                            _revision,
                            new DocumentRevisionMetadata(_metadataAdapter));
                        break;
                }
            }
            else if (_revision.Document is GeneralDocument)
            {
                capabilityTeamMetadataSync = new GeneralDocumentSync(
                    _revision,
                    new DocumentRevisionMetadata(_metadataAdapter));
            }
            else
            {
                throw new NotImplementedException(
                    "Capability Team document type does not have a MetadataSync class implemented.");
            }

            return capabilityTeamMetadataSync;
        }
    }
}
