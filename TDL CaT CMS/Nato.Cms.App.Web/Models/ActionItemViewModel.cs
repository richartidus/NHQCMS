using System.Collections.Generic;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Contains the logic and view properties for an Action item.
    /// </summary>
    public class ActionItemViewModel
    {
        /// <summary>
        /// An Id (usually for deleting).
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Identifies the Action Item
        /// </summary>
        public int ActionItemId { get; set; }

        /// <summary>
        /// The number given to this action item for a particular meeting.
        /// This is automatically generated if it is left empty, otherwise
        /// an Action Item will be "updated".
        /// </summary>
        public int? ActionItemNumber { get; set; }

        public int? ReportAgendaItemId { get; set; }

        /// <summary>
        /// Meeting that the Action Item belongs to.
        /// </summary>
        public int MeetingId { get; set; }

        public int AgendaItemId { get; set; }

        /// <summary>
        /// Meetings have numbers, this is often displayed next to the <see cref="ActionItemNumber"/>.
        /// </summary>
        public int MeetingNumber { get; set; }

        /// <summary>
        /// Description of this particular Action Item.
        /// This can change from one meeting to another.
        /// </summary>
        public string ActionDescription { get; set; }

        /// <summary>
        /// Deadline of the Action Item.
        /// This can change from one meeting to another.
        /// </summary>
        public string Deadline { get; set; }

        /// <summary>
        /// The Status of an Action Item as set by the Record of Meeting.
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// The status of the Action Item (true=open).
        /// </summary>
        public bool OpenClosed { get; set; }

        /// <summary>
        /// This can change from one meeting to another.
        /// </summary>
        public IEnumerable<ActioneeInclusionViewModel> Nations { get; set; }

        /// <summary>
        /// Silence Procedure.
        /// This can change from one meeting to another.
        /// </summary>
        public bool SilenceProcedure { get; set; }

        /// <summary>
        /// When True, All Nations and SC's are selected.
        /// </summary>
        public bool All { get; set; }

        /// <summary>
        /// When editing an Action Item, the Action Item has to exist within the Database.
        /// If the element does exist, then the Success becomes true. On an Entity not found
        /// exception, the success is not modified and stays as false.
        /// </summary>
        public bool Success { get; set; }

        public bool Edited { get; set; }

        /// <summary>
        /// The result of the CarryOver, if true this == "checked".
        /// </summary>
        public string Checked { get; set; }

        /// <summary>
        /// Gets or sets the formatted number for the <see cref="AgendaActionItem"/>.
        /// </summary>
        public string FormattedNumber { get; set; }
    }
}
