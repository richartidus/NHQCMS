using System;
using Nato.Cms.Domain.Models;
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
    internal class MetadataSyncFactory
    {
        /// <summary>
        /// The revision containing metadata to update.
        /// </summary>
        private readonly Revision _revision;

        /// <summary>
        /// Adapter factory to get the correct metadata adapter.
        /// </summary>
        private readonly AdapterFactory _adapterFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="MetadataSyncFactory"/> class.
        /// </summary>
        /// <param name="revision">The revision containing metadata to update.</param>
        /// <param name="adapterFactory">Adapter factory to get the correct metadata adapter.</param>
        public MetadataSyncFactory(Revision revision, AdapterFactory adapterFactory)
        {
            _revision = revision;
            _adapterFactory = adapterFactory;
        }

        /// <summary>
        /// Gets the metadata sync for the revision this factory was created with.
        /// </summary>
        /// <returns>Created metadata sync for the revision of this factory.</returns>
        public IMetadataSync GetMetadataSync()
        {
            var metadataSync = default(IMetadataSync);
            var adapter = _adapterFactory.GetAdapter();

            if (_revision.Document is CapabilityTeamDocument || _revision.Document is GeneralDocument)
            {
                metadataSync = GetCapabilityTeamMetadataSync(adapter);
            }
            else if (_revision.Document is ImsDocument)
            {
                metadataSync = GetImsMetadataSync(adapter);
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
        private IMetadataSync GetImsMetadataSync(IMetadataAdapter metadataAdapter)
        {
            var imsMetadataSync = default(IMetadataSync);

            if (_revision.Document is Ac322Document)
            {
                imsMetadataSync = GetAc322MetadataSync(metadataAdapter);
            }
            else if (_revision.Document is ImstamDocument)
            {
                imsMetadataSync = new ImstamDocumentSync(
                    _revision,
                    new ImstamDocumentMetadata(metadataAdapter));
            }
            else if (_revision.Document is Nhqc3sDocument)
            {
                imsMetadataSync = new Nhqc3sDocumentSync(
                    _revision,
                    new Nhqc3sDocumentMetadata(metadataAdapter));
            }
            else if (_revision.Document is ImswmDocument)
            {
                imsMetadataSync = new ImswmDocumentSync(
                    _revision,
                    new ImswmDocumentMetadata(metadataAdapter));
            }
            else if (_revision.Document is ImsmDocument)
            {
                imsMetadataSync = new ImsmDocumentSync(
                    _revision,
                    new ImsmDocumentMetadata(metadataAdapter));
            }
            else if (_revision.Document is McmDocument)
            {
                imsMetadataSync = new McmDocumentSync(
                    _revision,
                    new McmDocumentMetadata(metadataAdapter));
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
        private IMetadataSync GetAc322MetadataSync(IMetadataAdapter metadataAdapter)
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
                    new ActionSheetMetadata(metadataAdapter));
            }
            else
            {
                ac322MetadataSync = new Ac322DocumentSync(
                    _revision,
                    new Ac322DocumentMetadata(metadataAdapter));
            }

            return ac322MetadataSync;
        }

        /// <summary>
        /// Gets the metadata sync for a CapabilityTeam document.
        /// </summary>
        /// <returns>The correct metadata sync for the document in the factory.</returns>
        private IMetadataSync GetCapabilityTeamMetadataSync(IMetadataAdapter metadataAdapter)
        {
            var capabilityTeamMetadataSync = default(IMetadataSync);

            if (_revision.Document is ChangeProposal)
            {
                capabilityTeamMetadataSync = new ChangeProposalSync(
                    _revision,
                    new ChangeProposalMetadata(metadataAdapter));
            }
            else if (_revision.Document is CapabilityTeamDocument)
            {
                capabilityTeamMetadataSync = new DocumentRevisionSync
                    <DocumentRevisionMetadata>(
                    _revision,
                    new DocumentRevisionMetadata(metadataAdapter));
            }
            else if (_revision.Document is GeneralDocument)
            {
                capabilityTeamMetadataSync = new GeneralDocumentSync(
                    _revision,
                    new DocumentRevisionMetadata(metadataAdapter));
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
