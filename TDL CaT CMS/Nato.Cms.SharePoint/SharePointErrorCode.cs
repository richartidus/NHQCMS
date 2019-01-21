using Microsoft.SharePoint.Client;

namespace Nato.Cms.SharePoint
{
    /// <summary>
    /// Error codes that can be returned as part of a SharePoint <see cref="ServerException"/>.
    /// </summary>
    /// <remarks>
    /// This class is for error codes that are not defined within SharePoint's own error code class.
    /// Check the <see cref="ClientErrorCodes"/> class before adding a new error code here.
    /// </remarks>
    public static class SharePointErrorCode
    {
        /// <summary>
        /// File is already checked out to the user.
        /// </summary>
        public const int FileCheckedOut = -2130575306;

        /// <summary>
        /// File is not checked out to the current user.
        /// </summary>
        public const int FileNotCheckedOutToUser = -2147024738;

        /// <summary>
        /// Directory not found on the server.
        /// </summary>
        public const int DirectoryNotFound = -2147024893;

        /// <summary>
        /// File not found on the server.
        /// </summary>
        public const int FileNotFound = -2147024894;

        /// <summary>
        /// Unable to open requested file.
        /// </summary>
        public const int CouldNotOpenFile = -2130247151;

        /// <summary>
        /// List Item not found on the server.
        /// </summary>
        public const int ItemNotFound = -2147024809;

        /// <summary>
        /// Could not sync metadata
        /// </summary>
        public const int CouldNotSyncMetadata = -2130575312;
    }
}
