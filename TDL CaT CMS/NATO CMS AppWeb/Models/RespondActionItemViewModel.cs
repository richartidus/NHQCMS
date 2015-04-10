using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Used when a Head of Delegation is responding to an Action Item.
    /// </summary>
    public class RespondActionItemViewModel
    {
        public MeetingActionItemStatusListViewModel ActionItem { get; set; }

        public SelectList DocumentTypes { get; set; }

        public SelectList Groups { get; set; }

        public int CurrentGroup { get; set; }
    }
}