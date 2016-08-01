namespace Nato.Cms.Domain.Services.DocumentService.Enums
{
    /// <summary>
    /// Represents the status of a draft SharePoint file.
    /// </summary>
    public enum DraftSharePointFileStatusEnum
    {
        /// <summary>
        /// Indicates that the file could not be found.
        /// </summary>
        FileNotFound,

        /// <summary>
        /// Indicates that the file has been checked in.
        /// </summary>
        CheckedIn,

        /// <summary>
        /// Indicates that the file has been checked out.
        /// </summary>
        CheckedOut
    }
}
