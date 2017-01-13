using System;
using System.IO;
using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Adapters
{
    internal class AdapterFactory
    {
        private readonly Stream _stream;

        private readonly IImsHeaderLogoFileService _imsHeaderLogoFileService;

        public AdapterFactory(Stream stream, IImsHeaderLogoFileService imsHeaderLogoFileService)
        {
            _stream = stream;
            _imsHeaderLogoFileService = imsHeaderLogoFileService;
        }

        public IOpenXmlMetadataAdapter GetAdapter()
        {
            var adapter = default(IOpenXmlMetadataAdapter);

            switch (GetAdapterType())
            {
                case AdapterType.Other:
                    throw new NotImplementedException();
                case AdapterType.Wordprocessing:
                    var wordprocessingDocument = WordprocessingDocument.Open(_stream, true);
                    adapter = new WordprocessingDocumentAdapter(wordprocessingDocument, _imsHeaderLogoFileService);
                    break;
                case AdapterType.Spreadsheet:
                    throw new NotImplementedException();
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
            else if (CanOpenAsSpreadsheet())
            {
                adapterType = AdapterType.Spreadsheet;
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

        private bool CanOpenAsSpreadsheet()
        {
            var canOpenAsSpreadsheet = true;

            try
            {
                SpreadsheetDocument.Open(_stream, true);
            }
            catch (OpenXmlPackageException)
            {
                canOpenAsSpreadsheet = false;
            }

            return canOpenAsSpreadsheet;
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
