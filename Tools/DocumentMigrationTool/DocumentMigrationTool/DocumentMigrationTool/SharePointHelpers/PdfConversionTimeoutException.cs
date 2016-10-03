using System;

namespace DocumentMigrationTool.SharePointHelpers
{
    /// <summary>
    /// Exception thrown when a PDF conversion times out on the SharePoint server.
    /// </summary>
    public class PdfConversionTimeoutException : Exception
    {
        /// <summary>
        /// Thrown when a PDF conversion times out on the SharePoint server.
        /// </summary>
        /// <param name="message">Error message for the exception.</param>
        public PdfConversionTimeoutException(string message)
            : base(message)
        {
        }
    }
}
