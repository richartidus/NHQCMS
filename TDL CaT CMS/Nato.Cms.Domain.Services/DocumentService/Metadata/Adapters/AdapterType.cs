using DocumentFormat.OpenXml.Packaging;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Adapters
{
    /// <summary>
    /// Types of adapters that can be used to update metadata.
    /// </summary>
    internal enum AdapterType
    {
        /// <summary>
        /// Adapter for updating metadata within non OpenXML documents
        /// </summary>
        NonOpenXml,

        /// <summary>
        /// Adapter for updating metadata within <see cref="WordprocessingDocument"/>.
        /// </summary>
        Wordprocessing,

        /// <summary>
        /// Adapter for updating metadata within <see cref="PresentationDocument"/>.
        /// </summary>
        Presentation,

        /// <summary>
        /// Adapter for updating metadata within <see cref="SpreadsheetDocument"/>.
        /// </summary>
        Spreadsheet
    }
}
