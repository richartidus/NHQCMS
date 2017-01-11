using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Adapters;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Ims
{
    /// <summary>
    /// Class for working with metadata in an OpenXmlWordprocessing object for IMS.
    /// </summary>
    internal abstract class ImsOpenXmlWordprocessingMetadataHandler : OpenXmlPackageMetadataHandler<WordprocessingDocument>
    {
        /// <summary>
        /// Creates a new handler to work with properties within an OpenXML word processing document for IMS.
        /// </summary>
        protected ImsOpenXmlWordprocessingMetadataHandler(IOpenXmlMetadataAdapter<WordprocessingDocument> metadataAdapter)
            : base(metadataAdapter)
        {
        }
    }
}
