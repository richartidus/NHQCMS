using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Represents a checkable item which is linked to another item in a LinkedCheckableListTable EditorFor view
    /// </summary>
    public class LinkedCheckableListTableViewModel : CheckableListTableViewModel
    {
        /// <summary>
        /// The ID of the item this item is linked to. For use in client-side scripts.
        /// </summary>
        public int LinkedId { get; set; }
    }
}