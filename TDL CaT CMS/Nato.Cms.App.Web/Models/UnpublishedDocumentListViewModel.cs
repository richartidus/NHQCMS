using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for a list of draft documents in a group.
    /// </summary>
    public class UnpublishedDocumentListViewModel
    {
        /// <summary>
        /// The group the draft documents are for.
        /// </summary>
        public string Group { get; set; }

        /// <summary>
        /// Enumerable of unpublished documents.
        /// </summary>
        public IEnumerable<UnpublishedDocumentListItemViewModel> UnpublishedDocuments { get; set; }
    }
}
