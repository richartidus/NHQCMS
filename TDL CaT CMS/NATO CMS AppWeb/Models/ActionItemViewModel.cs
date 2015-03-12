using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Contains the logic and view properties for an Action item.
    /// </summary>
    public class ActionItemViewModel
    {
        /// <summary>
        /// Identifies the Action Item
        /// </summary>
        public int ActionItemId { get; set; }

        /// <summary>
        /// The number given to this action item for a particular meeting.
        /// This is automatically generated if it is left empty, otherwise
        /// an Action Item will be "updated".
        /// </summary>
        public int ActionItemNumber { get; set; }

        /// <summary>
        /// Meeting that the Action Item belongs to.
        /// </summary>
        public int MeetingId { get; set; }

        /// <summary>
        /// Description of this particular Action Item.
        /// This can change from one meeting to another.
        /// </summary>
        public string ActionDescription { get; set; }

        /// <summary>
        /// Deadline of the Action Item.
        /// This can change from one meeting to another.
        /// </summary>
        public DateTime Deadline { get; set; }

        /// <summary>
        /// Nations that are exempt with this Action.
        /// This can change from one meeting to another.
        /// </summary>
        public IEnumerable<DocumentOwnerViewModel> NationsExempt { get; set; }

        /// <summary>
        /// Nations that are include with this Action.
        /// This can change from one meeting to another.
        /// </summary>
        public IEnumerable<DocumentOwnerViewModel> NationsIncluded { get; set; }

        /// <summary>
        /// Silence Procedure.
        /// This can change from one meeting to another.
        /// </summary>
        public bool SilenceProcedure { get; set; }
    }
}