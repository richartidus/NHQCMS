using System;
using System.Collections.Generic;
using System.IO;
using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Services.DocumentService.Extensions;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers
{
    /// <summary>
    /// Class for working with metadata in an OpenXmlWordprocessing object.
    /// Also contains base properties used by all documents.
    /// </summary>
    internal class BaseOpenXmlWordprocessingMetadataHandler : OpenXmlPackageMetadataHandler
    {
        /// <summary>
        /// The OpenXML document containing the metadata to update.
        /// </summary>
        private readonly WordprocessingDocument _wordprocessingDocument;

        /// <summary>
        /// Creates a new handler to work with properties within an OpenXML word processing document.
        /// </summary>
        public BaseOpenXmlWordprocessingMetadataHandler(Stream stream, File file)
            : base(stream, file)
        {
            _wordprocessingDocument = WordprocessingDocument.Open(stream, true);
        }

        /// <summary>
        /// The title of the documents.
        /// </summary>
        /// <remarks>
        /// Title is not a server property.
        /// It is a core property of OpenXML and is accessed differently to server properties.
        /// </remarks>
        public string Title
        {
            get { return _wordprocessingDocument.PackageProperties.Title.GetWhitespaceAsNull(); }
            set { _wordprocessingDocument.PackageProperties.Title = value; }
        }

        /// <summary>
        /// The Releasability server property of the document.
        /// </summary>
        public string Releasability
        {
            get { return ServerProperties["Releasability"]; }
            set { ServerProperties["Releasability"] = value; }
        }

        /// <summary>
        /// The Classification server property of the document.
        /// </summary>
        public string Classification
        {
            get { return ServerProperties["Classification"]; }
            set { ServerProperties["Classification"] = value; }
        }

        /// <summary>
        /// The DocumentDate server property of the document.
        /// </summary>
        public DateTime DocumentDate
        {
            get { return DateTime.Parse(ServerProperties["DocumentDate"]); }
            set { ServerProperties["DocumentDate"] = value.ToString("s") + "Z"; }
        }

        /// <summary>
        /// Gets <see cref="_wordprocessingDocument"/> as a <see cref="OpenXmlPackage"/>.
        /// </summary>
        protected override OpenXmlPackage OpenXmlPackage => _wordprocessingDocument;

        /// <summary>
        /// Gets the <see cref="CustomXmlPart"/>s associated with the document.
        /// </summary>
        protected override IEnumerable<CustomXmlPart> PackageCustomXmlParts =>
            _wordprocessingDocument.MainDocumentPart.CustomXmlParts;
    }
}
