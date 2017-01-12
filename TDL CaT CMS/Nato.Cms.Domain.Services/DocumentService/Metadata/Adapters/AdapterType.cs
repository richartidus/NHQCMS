using DocumentFormat.OpenXml.Packaging;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Adapters
{
    /// <summary>
    /// Types of adapters that can be used to update metadata.
    /// </summary>
    internal enum AdapterType
    {
        /// <summary>
        /// Adapter that does not match the other types.
        /// </summary>
        Other,

        /// <summary>
        /// Adapter for updating metadata within <see cref="WordprocessingDocument"/>.
        /// </summary>
        Wordprocessing,

        /// <summary>
        /// Adapter for updating metadata within <see cref="SpreadsheetDocument"/>.
        /// </summary>
        Spreadsheet,

        /// <summary>
        /// Adapter for updating metadata within <see cref="PresentationDocument"/>.
        /// </summary>
        Presentation
    }
}
