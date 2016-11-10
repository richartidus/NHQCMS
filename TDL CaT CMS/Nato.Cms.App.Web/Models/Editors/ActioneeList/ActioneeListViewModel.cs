using System.Collections.Generic;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.App.Web.Models.Editors.ActioneeList
{
    /// <summary>
    /// View model for editors which have a list of <see cref="DocumentOwner"/> (actionees).
    /// </summary>
    public class ActioneeListViewModel
    {
        /// <summary>
        /// Gets or sets the items to show in the list.
        /// </summary>
        public IEnumerable<ActioneeListViewModelItem> Items { get; set; }
            = new List<ActioneeListViewModelItem>();
    }
}