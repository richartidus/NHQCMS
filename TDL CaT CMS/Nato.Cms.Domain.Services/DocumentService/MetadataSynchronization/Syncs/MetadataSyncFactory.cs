using System;
using System.IO;
using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.OpenXmlMetadataHandlers.Adapters;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.OpenXmlMetadataHandlers.DgwmRevision;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.OpenXmlMetadataHandlers.DocumentRevision;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.Sync.DgwmRevision;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.Sync.DocumentRevision;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;

namespace Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.Sync
{
    public class MetadataSyncFactory
    {
        /// <summary>
        /// The revision containing metadata to update.
        /// </summary>
        private readonly Revision _revision;

        /// <summary>
        /// The OpenXML document containing metadata to update.
        /// </summary>
        private readonly Stream m_stream;

        /// <summary>
        /// Service to use when working with files for <see cref="ImsHeaderLogo"/>s.
        /// </summary>
        private readonly IImsHeaderLogoFileService _imsHeaderLogoFileService;

        /// <summary>
        /// Creates a new MetadataSync factory using the passed objects.
        /// </summary>
        /// <param name="revision">The revision containing metadata to update.</param>
        /// <param name="stream">The SharePoint file to updated the metadata of.</param>
        /// <param name="imsHeaderLogoFileService">Service to use when working with files for <see cref="ImsHeaderLogo"/>s.</param>
        public MetadataSyncFactory(Revision revision, Stream stream, IImsHeaderLogoFileService imsHeaderLogoFileService)
        {
            _revision = revision;
            m_stream = stream;
            _imsHeaderLogoFileService = imsHeaderLogoFileService;
        }

        public IMetadataSync GetMetadataSyncForDocumentType()
        {
            var metadataSync = default(IMetadataSync);

            var wordprocessingDocument = WordprocessingDocument.Open(m_stream, true);
            var adapter = new WordprocessingDocumentAdapter(wordprocessingDocument, _imsHeaderLogoFileService);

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
        private IMetadataSync GetImsMetadataSync(IOpenXmlMetadataAdapter metadataAdapter)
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
        private IMetadataSync GetAc322MetadataSync(IOpenXmlMetadataAdapter metadataAdapter)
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
        private IMetadataSync GetCapabilityTeamMetadataSync(IOpenXmlMetadataAdapter metadataAdapter)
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
            else
            {
                throw new NotImplementedException(
                    "Capability Team document type does not have a MetadataSync class implemented.");
            }

            return capabilityTeamMetadataSync;
        }
    }
}
