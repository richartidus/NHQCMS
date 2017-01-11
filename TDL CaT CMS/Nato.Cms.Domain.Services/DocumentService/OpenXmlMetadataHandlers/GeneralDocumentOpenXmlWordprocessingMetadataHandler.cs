using System;
using System.IO;
using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Adapters;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers
{
    /// <summary>
    /// Class for working with metadata in an OpenXmlWordProcessing object for a <see cref="GeneralDocument"/>.
    /// </summary>
    internal class GeneralDocumentOpenXmlWordprocessingMetadataHandler
        : OpenXmlPackageMetadataHandler<WordprocessingDocument>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GeneralDocumentOpenXmlWordprocessingMetadataHandler"/> class.
        /// </summary>
        /// <param name="stream">Stream for the document.</param>
        /// <param name="file">Sharepoint that is being handled.</param>
        public GeneralDocumentOpenXmlWordprocessingMetadataHandler(IOpenXmlMetadataAdapter<WordprocessingDocument> metadataAdapter)
            : base(metadataAdapter)
        {
        }

        /// <summary>
        /// Gets or sets the DocumentNumber server property of the document.
        /// </summary>
        public string DocumentNumber
        {
            get { return MetadataAdapter.GetServerProperty("DocumentNumber"); }
            set { MetadataAdapter.SetServerProperty("DocumentNumber", value); }
        }

        /// <summary>
        ///  Gets or sets the Revision server property of the document.
        /// </summary>
        public int Revision
        {
            get { return Convert.ToInt32(MetadataAdapter.GetServerProperty("Revision")); }
            set { MetadataAdapter.SetServerProperty("Revision", value.ToString()); }
        }

        /// <summary>
        ///  Gets or sets the Originator server property of the document.
        /// </summary>
        public string Originator
        {
            get { return MetadataAdapter.GetServerProperty("Originator"); }
            set { MetadataAdapter.SetServerProperty("Originator", value); }
        }

        /// <summary>
        ///  Gets or sets the Group server property of the document.
        /// </summary>
        public string Group
        {
            get { return MetadataAdapter.GetServerProperty("DocumentGroup"); }
            set { MetadataAdapter.SetServerProperty("DocumentGroup", value); }
        }
    }
}
