using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Represents a checkable item which is linked to another item in a LinkedCheckableListTable EditorFor view
    /// </summary>
    public class LinkedCheckableListTableViewModel : CheckableListTableViewModel
    {
        /// <summary>
        /// Gets or sets the ids of the items this item is linked to. For use in client-side scripts.
        /// </summary>
        public IEnumerable<int> LinkedIds { get; set; }
    }
}
