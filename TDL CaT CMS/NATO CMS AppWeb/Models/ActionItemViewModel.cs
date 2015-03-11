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
        /// The Id that the Action Item belongs to
        /// </summary>
        public int AgendaItemId { get; set; }

        /// <summary>
        /// The Id of an Action Item from the previous meeting to the one that is currently being managed.
        /// </summary>
        public int ActionItemId { get; set; }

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
        /// Nations that are included with this Action.
        /// This can change from one meeting to another.
        /// </summary>
        public IEnumerable<Nation> Nations { get; set; }

        /// <summary>
        /// Silence Procedure.
        /// This can change from one meeting to another.
        /// </summary>
        public bool SilenceProcedure { get; set; }
    }
}