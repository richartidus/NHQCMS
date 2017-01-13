using System;
using System.IO;
using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Adapters
{
    internal class AdapterFactory
    {
        private readonly File _sharePointFile;

        private readonly Stream _stream;

        private readonly IImsHeaderLogoFileService _imsHeaderLogoFileService;

        public AdapterFactory(Stream stream, IImsHeaderLogoFileService imsHeaderLogoFileService)
        {
            _stream = stream;
            _imsHeaderLogoFileService = imsHeaderLogoFileService;
        }

        public AdapterFactory(File sharePointFile, Stream stream, IImsHeaderLogoFileService imsHeaderLogoFileService)
        {
            _sharePointFile = sharePointFile;
            _stream = stream;
            _imsHeaderLogoFileService = imsHeaderLogoFileService;
        }

        public IMetadataAdapter GetAdapter()
        {
            var adapter = default(IMetadataAdapter);

            switch (GetAdapterType())
            {
                case AdapterType.Other:
                    if (_sharePointFile == null)
                    {
                        throw new NotImplementedException(
                            $"Cannot sync metadata of non-OpenXML documents when {nameof(_sharePointFile)} is null.");
                    }

                    adapter = new OtherAdapter(_sharePointFile);
                    break;
                case AdapterType.Wordprocessing:
                    var wordprocessingDocument = WordprocessingDocument.Open(_stream, true);
                    adapter = new WordprocessingDocumentAdapter(wordprocessingDocument, _imsHeaderLogoFileService);
                    break;
                case AdapterType.Presentation:
                    var presentationDocument = PresentationDocument.Open(_stream, true);
                    adapter = new PresentationDocumentAdapter(presentationDocument);
                    break;
                default:
                    throw new NotImplementedException();
            }

            return adapter;
        }

        private AdapterType GetAdapterType()
        {
            var adapterType = AdapterType.Other;

            if (CanOpenAsWordprocessing())
            {
                adapterType = AdapterType.Wordprocessing;
            }
            else if (CanOpenAsPresentation())
            {
                adapterType = AdapterType.Presentation;
            }

            return adapterType;
        }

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
            }

            return canOpenAsWord;
        }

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
            }

            return canOpenAsPresentation;
        }
    }
}
