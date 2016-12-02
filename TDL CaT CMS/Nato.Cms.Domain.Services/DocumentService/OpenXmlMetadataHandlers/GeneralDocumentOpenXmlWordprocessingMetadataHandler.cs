using System.IO;
using Nato.Cms.Domain.Models;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers
{
    /// <summary>
    /// Class for working with metadata in an OpenXmlWordProcessing object for a <see cref="GeneralDocument"/>.
    /// </summary>
    public class GeneralDocumentOpenXmlWordprocessingMetadataHandler
        : BaseOpenXmlWordprocessingMetadataHandler
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GeneralDocumentOpenXmlWordprocessingMetadataHandler"/> class.
        /// </summary>
        /// <param name="stream">Stream for the document.</param>
        /// <param name="file">Sharepoint that is being handled.</param>
        public GeneralDocumentOpenXmlWordprocessingMetadataHandler(Stream stream, File file)
            : base(stream, file)
        {
        }
    }
}
