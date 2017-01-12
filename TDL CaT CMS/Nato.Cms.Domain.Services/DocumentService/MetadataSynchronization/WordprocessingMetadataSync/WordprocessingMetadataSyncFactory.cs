using System;
using System.IO;
using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.WordprocessingMetadataSync.CapabilityTeam;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.WordprocessingMetadataSync.GeneralDocument;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.WordprocessingMetadataSync.Ims;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Adapters;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.DgwmRevision;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.DocumentRevision;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;
using File = Microsoft.SharePoint.Client.File;
using GeneralDoc = Nato.Cms.Domain.Models.GeneralDocument;

namespace Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.WordprocessingMetadataSync
{
    /// <summary>
    /// Gets the correct metadata sync class for given objects.
    /// </summary>
    internal class WordprocessingMetadataSyncFactory
    {
        /// <summary>
        /// The revision containing metadata to update.
        /// </summary>
        private readonly Revision _revision;

        /// <summary>
        /// The SharePoint file to use for updating.
        /// </summary>
        private readonly File _sharePointFile;

        /// <summary>
        /// The OpenXML document containing metadata to update.
        /// </summary>
        private readonly Stream _stream;

        /// <summary>
        /// Service to use when working with files for <see cref="ImsHeaderLogo"/>s.
        /// </summary>
        private readonly IImsHeaderLogoFileService _imsHeaderLogoFileService;

        /// <summary>
        /// Initializes a new instance of the <see cref="WordprocessingMetadataSyncFactory"/> class.
        /// </summary>
        /// <param name="revision">The revision containing metadata to update.</param>
        /// <param name="stream">The stream using to update.</param>
        /// <param name="sharePointFile">The SharePoint file to use for updating.</param>
        /// <param name="imsHeaderLogoFileService">Service to use when working with files for <see cref="ImsHeaderLogo"/>s.</param>
        public WordprocessingMetadataSyncFactory(Revision revision, Stream stream, File sharePointFile, IImsHeaderLogoFileService imsHeaderLogoFileService)
        {
            _revision = revision;
            _stream = stream;
            _sharePointFile = sharePointFile;
            _imsHeaderLogoFileService = imsHeaderLogoFileService;
        }

        /// <summary>
        /// Gets the metadata sync class for the passed revision.
        /// </summary>
        /// <returns>Correct MetadataSync class for the passed revisions document type.</returns>
        public IMetadataSync GetMetadataSyncForDocumentType()
        {
            var metadataSync = default(IMetadataSync);

            if (_revision.Document is CapabilityTeamDocument)
            {
                metadataSync = GetCapabilityTeamMetadataSync();
            }
            else if (_revision.Document is GeneralDoc)
            {
                metadataSync = GetGeneralDocumentMetadataSync();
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
            var wordprocessingDocument = WordprocessingDocument.Open(_stream, true);
            var adapter = new WordprocessingDocumentAdapter(wordprocessingDocument, _imsHeaderLogoFileService);

            if (_revision.Document is Ac322Document)
            {
                imsMetadataSync = GetAc322MetadataSync();
            }
            else if (_revision.Document is ImstamDocument)
            {
                imsMetadataSync = new ImstamMetadataSync(
                    _revision,
                    new ImstamDocumentMetadata(adapter));
            }
            else if (_revision.Document is Nhqc3sDocument)
            {
                imsMetadataSync = new Nhqc3sMetadataSync(
                    _revision,
                    new Nhqc3sDocumentMetadata(adapter));
            }
            else if (_revision.Document is ImswmDocument)
            {
                imsMetadataSync = new ImswmMetadataSync(
                    _revision,
                    new ImswmDocumentMetadata(adapter));
            }
            else if (_revision.Document is ImsmDocument)
            {
                imsMetadataSync = new ImsmMetadataSync(
                    _revision,
                    new ImsmDocumentMetadata(adapter));
            }
            else if (_revision.Document is McmDocument)
            {
                imsMetadataSync = new McmMetadataSync(
                    _revision,
                    new McmDocumentMetadata(adapter));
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
            var wordprocessingDocument = WordprocessingDocument.Open(_stream, true);
            var adapter = new WordprocessingDocumentAdapter(wordprocessingDocument, _imsHeaderLogoFileService);

            var ac322Document = _revision.Document as Ac322Document;
            if (ac322Document == null)
            {
                throw new InvalidCastException("Document is not an AC/322 document.");
            }

            if (ac322Document.SubType == Ac322DocumentSubType.ActionSheet)
            {
                ac322MetadataSync = new ActionSheetMetadataSync(
                    _revision,
                    new ActionSheetMetadata(adapter));
            }
            else
            {
                ac322MetadataSync = new Ac322MetadataSync(
                    _revision,
                    new Ac322DocumentMetadata(adapter));
            }

            return ac322MetadataSync;
        }

        /// <summary>
        /// Retrieve the metadata sync for a <see cref="GeneralDoc"/>.
        /// </summary>
        /// <returns><see cref="GeneralDoc"/> metadata sync type.</returns>
        private IMetadataSync GetGeneralDocumentMetadataSync()
        {
            var wordprocessingDocument = WordprocessingDocument.Open(_stream, true);
            var adapter = new WordprocessingDocumentAdapter(wordprocessingDocument, _imsHeaderLogoFileService);

            return new GeneralDocumentMetadataSync(
                _revision,
                new DocumentRevisionMetadata(adapter));
        }

        /// <summary>
        /// Gets the metadata sync for a CapabilityTeam document.
        /// </summary>
        /// <returns>The correct metadata sync for the document in the factory.</returns>
        private IMetadataSync GetCapabilityTeamMetadataSync()
        {
            var wordprocessingDocument = WordprocessingDocument.Open(_stream, true);
            var adapter = new WordprocessingDocumentAdapter(wordprocessingDocument, _imsHeaderLogoFileService);

            var capabilityTeamMetadataSync = default(IMetadataSync);

            if (_revision.Document is ChangeProposal)
            {
                capabilityTeamMetadataSync = new ChangeProposalMetadataSync(
                    _revision,
                    new ChangeProposalMetadata(adapter));
            }
            else if (_revision.Document is CapabilityTeamDocument)
            {
                capabilityTeamMetadataSync = new CapabilityTeamMetadataSync
                    <DocumentRevisionMetadata>(
                    _revision,
                    new DocumentRevisionMetadata(adapter));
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
