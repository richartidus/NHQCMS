using System.IO;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Ims
{
    /// <summary>
    /// Class for working with metadata in an OpenXmlWordprocessing object for IMS.
    /// </summary>
    internal abstract class ImsOpenXmlWordprocessingMetadataHandler : BaseOpenXmlWordprocessingMetadataHandler
    {
        /// <summary>
        /// Creates a new handler to work with properties within an OpenXML word processing document for IMS.
        /// </summary>
        /// <param name="wordprocessingDocument">The IMS document containing the properties to work with.</param>
        protected ImsOpenXmlWordprocessingMetadataHandler(Stream documentStream, File sharePointFile)
            : base(documentStream, sharePointFile)
        {
        }
    }
}
