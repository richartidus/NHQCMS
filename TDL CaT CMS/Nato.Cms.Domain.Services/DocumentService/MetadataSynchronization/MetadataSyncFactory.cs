using System;
using System.IO;
using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.WordprocessingMetadataSync;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization
{
    public class MetadataSyncFactory
    {
        /// <summary>
        /// The revision containing metadata to update.
        /// </summary>
        private readonly Revision m_revision;

        /// <summary>
        /// The OpenXML document containing metadata to update.
        /// </summary>
        private readonly File m_sharePointFile;

        /// <summary>
        /// Service to use when working with files for <see cref="ImsHeaderLogo"/>s.
        /// </summary>
        private readonly IImsHeaderLogoFileService _imsHeaderLogoFileService;

        /// <summary>
        /// Creates a new MetadataSync factory using the passed objects.
        /// </summary>
        /// <param name="revision">The revision containing metadata to update.</param>
        /// <param name="sharePointFile">The SharePoint file to updated the metadata of.</param>
        /// <param name="imsHeaderLogoFileService">Service to use when working with files for <see cref="ImsHeaderLogo"/>s.</param>
        public MetadataSyncFactory(Revision revision, File sharePointFile, IImsHeaderLogoFileService imsHeaderLogoFileService)
        {
            m_revision = revision;
            m_sharePointFile = sharePointFile;
            _imsHeaderLogoFileService = imsHeaderLogoFileService;
        }

        public IMetadataSync GetMetadataSyncForDocumentType()
        {
            var metadataSync = default(IMetadataSync);

            var remoteFileStream = m_sharePointFile.OpenBinaryStream();
            m_sharePointFile.Context.Load(m_sharePointFile);
            m_sharePointFile.Context.ExecuteQuery();

            var localStream = new MemoryStream();
            remoteFileStream.Value.CopyTo(localStream);

            try
            {
                if (Path.GetExtension(m_sharePointFile.Name) != ".docx")
                {
                    throw new FileFormatException("Wordprocessing cannot process this type of file.");
                }

                var wordProcessingMetadataSyncFactory = new WordprocessingMetadataSyncFactory(
                    m_revision,
                    localStream,
                    m_sharePointFile,
                    _imsHeaderLogoFileService);
                metadataSync = wordProcessingMetadataSyncFactory.GetMetadataSyncForDocumentType();
            }
            catch (Exception exception)
            {
                if (exception is OpenXmlPackageException || exception is FileFormatException)
                {
                    metadataSync =
                        SharePointMetadataMappers.SharePointMetadataMapperFactory.GetMapperForDocumentType(
                            m_revision,
                            m_sharePointFile);
                }
                else
                {
                    throw;
                }
            }

            return metadataSync;
        }
    }
}
