using System.ComponentModel;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.ActionItemStatusList;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Used when a Head of Delegation is responding to an Action Item.
    /// </summary>
    public class RespondActionItemViewModel
    {
        public ActionItemStatusViewModel ActionItem { get; set; }

        public SelectList DocumentTypes { get; set; }

        public SelectList Groups { get; set; }

        public int CurrentGroup { get; set; }

        [DisplayName("Limit documents to the last two meetings")]
        public bool LimitDocumentsToLastTwoMeetings { get; set; } = true;
    }
}
