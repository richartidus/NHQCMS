using System;
using System.IO;
using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Adapters
{
    /// <summary>
    /// Factory to get the correct <see cref="IMetadataAdapter"/> for a file.
    /// </summary>
    public class AdapterFactory
    {
        /// <summary>
        /// SharePoint file containing metadata to be updated.
        /// </summary>
        /// <remarks>This can be null if the file is not in SharePoint.</remarks>
        private readonly File _sharePointFile;

        /// <summary>
        /// Steam of a file containing metadata to be updated.
        /// </summary>
        private readonly Stream _stream;

        /// <summary>
        /// Service to work with <see cref="ImsHeaderLogo"/>s.
        /// </summary>
        private readonly IImsHeaderLogoFileService _imsHeaderLogoFileService;

        /// <summary>
        /// Indicates whether the file is an existing draft.
        /// </summary>
        private readonly bool _isExistingDraft;

        /// <summary>
        /// Initializes a new instance of the <see cref="AdapterFactory"/> class.
        /// </summary>
        /// <param name="sharePointFile">SharePoint file containing metadata to be updated.</param>
        /// <param name="stream">Steam of file containing metadata to be updated.</param>
        /// <param name="imsHeaderLogoFileService">Service to work with <see cref="ImsHeaderLogo"/>s.</param>
        public AdapterFactory(File sharePointFile, Stream stream, IImsHeaderLogoFileService imsHeaderLogoFileService)
        {
            _sharePointFile = sharePointFile;
            _stream = stream;
            _imsHeaderLogoFileService = imsHeaderLogoFileService;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AdapterFactory"/> class.
        /// </summary>
        /// <param name="sharePointFile">SharePoint file containing metadata to be updated.</param>
        /// <param name="stream">Steam of file containing metadata to be updated.</param>
        /// <param name="imsHeaderLogoFileService">Service to work with <see cref="ImsHeaderLogo"/>s.</param>
        /// <param name="isExistingDraft">Indicates whether the draft is an existing draft.</param>
        public AdapterFactory(File sharePointFile, Stream stream, IImsHeaderLogoFileService imsHeaderLogoFileService, bool isExistingDraft)
        {
            _sharePointFile = sharePointFile;
            _stream = stream;
            _imsHeaderLogoFileService = imsHeaderLogoFileService;
            _isExistingDraft = isExistingDraft;

        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AdapterFactory"/> class.
        /// </summary>
        /// <param name="stream">Steam of file containing metadata to be updated.</param>
        /// <param name="imsHeaderLogoFileService">Service to work with <see cref="ImsHeaderLogo"/>s.</param>
        public AdapterFactory(Stream stream, IImsHeaderLogoFileService imsHeaderLogoFileService)
        {
            _stream = stream;
            _imsHeaderLogoFileService = imsHeaderLogoFileService;
        }

        /// <summary>
        /// Gets the metadata adapter for the file this factory was created with.
        /// </summary>
        /// <returns>Created metadata adapter for the file of this factory.</returns>
        public IMetadataAdapter GetAdapter()
        {
            var adapter = default(IMetadataAdapter);

            switch (GetAdapterType())
            {
                case AdapterType.NonOpenXml:
                    adapter = new NonOpenXmlAdapter(_sharePointFile);
                    break;
                case AdapterType.Wordprocessing:
                    var wordprocessingDocument = WordprocessingDocument.Open(_stream, true);
                    adapter = new WordprocessingDocumentAdapter(wordprocessingDocument, _imsHeaderLogoFileService, _isExistingDraft);
                    break;
                case AdapterType.Presentation:
                    var presentationDocument = PresentationDocument.Open(_stream, true);
                    adapter = new PresentationDocumentAdapter(presentationDocument);
                    break;
                case AdapterType.Spreadsheet:
                    var spreadsheetDocument = SpreadsheetDocument.Open(_stream, true);
                    adapter = new SpreadsheetDocumentAdapter(spreadsheetDocument);
                    break;
                default:
                    throw new NotImplementedException($"{nameof(AdapterType)} not implemented.");
            }

            return adapter;
        }

        /// <summary>
        /// Gets the adapter type required to sync the metadata of the file this factory was created with.
        /// </summary>
        /// <returns>Adapter type required to sync metadata.</returns>
        private AdapterType GetAdapterType()
        {
            var adapterType = AdapterType.NonOpenXml;

            if (CanOpenAsWordprocessing())
            {
                adapterType = AdapterType.Wordprocessing;
            }
            else if (CanOpenAsPresentation())
            {
                adapterType = AdapterType.Presentation;
            }
            else if (CanOpenAsSpreadsheet())
            {
                adapterType = AdapterType.Spreadsheet;
            }

            return adapterType;
        }

        /// <summary>
        /// Check if the file this factory is for can be opened as a <see cref="WordprocessingDocument"/>.
        /// </summary>
        /// <returns>True if file is a <see cref="WordprocessingDocument"/>, false otherwise.</returns>
        private bool CanOpenAsWordprocessing()
        {
            var canOpenAsWord = true;

            try
            {
                WordprocessingDocument.Open(_stream, true);
            }
            catch (Exception exception)
            {
                if (exception is OpenXmlPackageException || exception is FileFormatException)
                {
                    canOpenAsWord = false;
                }
                else
                {
                    throw;
                }
            }

            return canOpenAsWord;
        }

        /// <summary>
        /// Check if the file this factory is for can be opened as a <see cref="PresentationDocument"/>.
        /// </summary>
        /// <returns>True if file is a <see cref="PresentationDocument"/>, false otherwise.</returns>
        private bool CanOpenAsPresentation()
        {
            var canOpenAsPresentation = true;

            try
            {
                PresentationDocument.Open(_stream, true);
            }
            catch (Exception exception)
            {
                if (exception is OpenXmlPackageException || exception is FileFormatException)
                {
                    canOpenAsPresentation = false;
                }
                else
                {
                    throw;
                }
            }

            return canOpenAsPresentation;
        }

        /// <summary>
        /// Check if the file this factory is for can be opened as a <see cref="SpreadsheetDocument"/>.
        /// </summary>
        /// <returns>True if file is a <see cref="SpreadsheetDocument"/>, false otherwise.</returns>
        private bool CanOpenAsSpreadsheet()
        {
            var canOpenAsSpreadsheet = true;

            try
            {
                SpreadsheetDocument.Open(_stream, true);
            }
            catch (Exception exception)
            {
                if (exception is OpenXmlPackageException || exception is FileFormatException)
                {
                    canOpenAsSpreadsheet = false;
                }
                else
                {
                    throw;
                }
            }

            return canOpenAsSpreadsheet;
        }
    }
}
