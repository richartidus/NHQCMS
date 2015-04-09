using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for a list of draft documents in a group.
    /// </summary>
    public class DocumentDraftListViewModel
    {
        /// <summary>
        /// The group the draft documents are for.
        /// </summary>
        public string Group { get; set; }

        /// <summary>
        /// Enumerable of draft documents.
        /// </summary>
        public IEnumerable<DocumentDraftListItemViewModel> Drafts { get; set; }
    }
}