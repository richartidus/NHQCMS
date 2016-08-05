using System.Web.Mvc;
using Nato.Cms.App.Web.Models.ActionItems;
using Nato.Cms.App.Web.Models.ActionItemStatus;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Used when a Head of Delegation is responding to an Action Item.
    /// </summary>
    public class RespondActionItemViewModel
    {
        public RecordActionItemStatusViewModel ActionItem { get; set; }

        public SelectList DocumentTypes { get; set; }

        public SelectList Groups { get; set; }

        public int CurrentGroup { get; set; }
    }
}
