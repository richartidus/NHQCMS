using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Used when a Head of Delegation is responding to an Action Item.
    /// </summary>
    public class RespondActionItemViewModel
    {
        public MeetingActionItemStatusListViewModel ActionItem { get; set; }

        public List<DocumentTypeViewModel> DocumentTypes { get; set; }

        public List<GroupViewModel> Groups { get; set; }

        public List<DocumentViewModel> Documents { get; set; }
    }
}