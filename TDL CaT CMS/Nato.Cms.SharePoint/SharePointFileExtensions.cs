using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.SharePoint
{
    /// <summary>
    /// Extensions for SharePoint files.
    /// </summary>
    public static class SharePointFileExtensions
    {
        /// <summary>
        /// Checks to see if the SP server can convert the file to a PDF document.
        /// </summary>
        /// <param name="file">The file to check to see if it can be converted.</param>
        /// <returns>True if file can be converted, false otherwise.</returns>
        public static bool ConvertsToPdf(this File file)
        {
            return WasValidator.CanConvertFile(file);
        }
    }
}
