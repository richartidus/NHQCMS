using Microsoft.SharePoint.Client;

namespace Nato.Cms.SharePoint
{
    /// <summary>
    /// Contains definitions of SharePoint <see cref="List"/>s.
    /// </summary>
    public static class SharePointListDefinitions
    {
        /// <summary>
        /// Type ID for a Draft Revisions list.
        /// </summary>
        public const int DraftRevisionsTypeId = 15001;

        /// <summary>
        /// Type ID for a Published Revisions list.
        /// </summary>
        public const int PublishedRevisionsTypeId = 15002;
    }
}
