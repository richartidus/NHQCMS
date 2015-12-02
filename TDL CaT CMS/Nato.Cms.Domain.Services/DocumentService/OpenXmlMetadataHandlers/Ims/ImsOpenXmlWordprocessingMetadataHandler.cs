using DocumentFormat.OpenXml.Packaging;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Ims
{
    /// <summary>
    /// Class for working with metadata in an OpenXmlWordprocessing object for IMS.
    /// </summary>
    abstract class ImsOpenXmlWordprocessingMetadataHandler : BaseOpenXmlWordprocessingMetadataHandler
    {
        /// <summary>
        /// Creates a new handler to work with properties within an OpenXML word processing document for IMS.
        /// </summary>
        /// <param name="wordprocessingDocument">The IMS document containing the properties to work with.</param>
        protected ImsOpenXmlWordprocessingMetadataHandler(WordprocessingDocument wordprocessingDocument)
            : base(wordprocessingDocument) { }
    }
}
