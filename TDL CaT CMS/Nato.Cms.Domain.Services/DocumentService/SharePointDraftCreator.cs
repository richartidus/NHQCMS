using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Creates and stores draft documents within SharePoint.
    /// </summary>
    public class SharePointDraftCreator
    {
        /// <summary>
        /// Gets the title of the draft revisions list for the group the document belongs to.
        /// </summary>
        /// <param name="revision">The document revision of the draft to be stored.</param>
        /// <returns></returns>
        public static string GetDraftListTitle(Revision revision)
        {
            const string DRAFT_LIBRARY_SUFFIX = "Drafts";
            return string.Format("{0} {1}", revision.Document.SubmittedTo().Name, DRAFT_LIBRARY_SUFFIX);
        }
    }
}
