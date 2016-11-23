using System;
using System.IO;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.CapabilityTeam;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.Ims;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.CapabilityTeam;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Ims;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization
{
    /// <summary>
    /// Gets the correct metadata sync class for given objects.
    /// </summary>
    internal class WordprocessingMetadataSyncFactory
    {
        /// <summary>
        /// The revision containing metadata to update.
        /// </summary>
        private readonly Revision m_revision;

        private readonly File m_sharePointFile;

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
        /// <param name="imsHeaderLogoFileService">Service to use when working with files for <see cref="ImsHeaderLogo"/>s.</param>
        public WordprocessingMetadataSyncFactory(Revision revision, Stream stream, File sharePointFile, IImsHeaderLogoFileService imsHeaderLogoFileService)
        {
            m_revision = revision;
            m_stream = stream;
            m_sharePointFile = sharePointFile;
            _imsHeaderLogoFileService = imsHeaderLogoFileService;
        }

        /// <summary>
        /// Gets the metadata sync class for the passed revision.
        /// </summary>
        /// <returns>Correct MetadataSync class for the passed revisions document type.</returns>
        public IMetadataSync GetMetadataSyncForDocumentType()
        {
            var metadataSync = default(IMetadataSync);

            if (m_revision.Document is CapabilityTeamDocument)
            {
                metadataSync = GetCapabilityTeamMetadataSync();
            }
            else if (m_revision.Document is ImsDocument)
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

            if (m_revision.Document is Ac322Document)
            {
                imsMetadataSync = GetAc322MetadataSync();
            }
            else if (m_revision.Document is ImstamDocument)
            {
                imsMetadataSync = new ImstamMetadataSync(
                    m_revision,
                    new ImstamOpenXmlWordprocessingMetadataHandler(m_stream, m_sharePointFile));
            }
            else if (m_revision.Document is Nhqc3sDocument)
            {
                imsMetadataSync = new Nhqc3sMetadataSync(
                    m_revision,
                    new Nhqc3sOpenXmlWordprocessingMetadataHandler(m_stream, m_sharePointFile));
            }
            else if (m_revision.Document is ImswmDocument)
            {
                imsMetadataSync = new ImswmMetadataSync(
                    m_revision,
                    new ImswmOpenXmlWordprocessingMetadataHandler(m_stream, m_sharePointFile));
            }
            else if (m_revision.Document is ImsmDocument)
            {
                imsMetadataSync = new ImsmMetadataSync(
                    m_revision,
                    new ImsmOpenXmlWordprocessingMetadataHandler(m_stream, m_sharePointFile));
            }
            else if (m_revision.Document is McmDocument)
            {
                imsMetadataSync = new McmMetadataSync(
                    m_revision,
                    new McmOpenXmlWordprocessingMetadataHandler(m_stream, m_sharePointFile));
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

            var ac322Document = m_revision.Document as Ac322Document;
            if (ac322Document == null)
            {
                throw new InvalidCastException("Document is not an AC/322 document.");
            }

            if (ac322Document.SubType == Ac322DocumentSubType.ActionSheet)
            {
                ac322MetadataSync = new ActionSheetMetadataSync(
                    m_revision,
                    new ActionSheetOpenXmlWordprocessingMetadataHandler(m_stream, m_sharePointFile));
            }
            else
            {
                ac322MetadataSync = new Ac322MetadataSync(
                    m_revision,
                    new Ac322OpenXmlWordprocessingMetadataHandler(m_stream, m_sharePointFile),
                    _imsHeaderLogoFileService);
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

            if (m_revision.Document is ChangeProposal)
            {
                capabilityTeamMetadataSync = new ChangeProposalMetadataSync(
                    m_revision,
                    new ChangeProposalOpenXmlWordprocessingMetadataHandler(m_stream, m_sharePointFile));
            }
            else if (m_revision.Document is CapabilityTeamDocument)
            {
                capabilityTeamMetadataSync = new CapabilityTeamMetadataSync
                    <CapabilityTeamOpenXmlWordprocessingMetadataHandler>(
                    m_revision,
                    new CapabilityTeamOpenXmlWordprocessingMetadataHandler(m_stream, m_sharePointFile));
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
