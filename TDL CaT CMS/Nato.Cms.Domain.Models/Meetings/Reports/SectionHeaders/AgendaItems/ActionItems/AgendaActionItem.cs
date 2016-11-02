using System;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems
{
    /// <summary>
    /// A <see cref="BaseActionItem"/> that has been raised within an <see cref="Agenda"/>.
    /// </summary>
    public class AgendaActionItem : BaseActionItem
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaActionItem"/> class.
        /// </summary>
        /// <param name="id">Database ID for the item.</param>
        public AgendaActionItem(int id = default(int))
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaActionItem"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected AgendaActionItem()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="AgendaAgendaItem"/> the item was raised against.
        /// </summary>
        public virtual AgendaAgendaItem AgendaAgendaItem { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="AgendaAction"/> the item was raised against.
        /// </summary>
        public virtual AgendaAction AgendaAction { get; set; }

        /// <summary>
        /// Gets a value indicating whether the action item can have responses added to it.
        /// </summary>
        /// <remarks>
        /// - This only checks if the item itself can accept responses. It does not check if the user performing the
        ///   action has permission to respond.
        /// - An agenda action item is accepting responses if:
        ///     1) <see cref="BaseActionItem.Deadline"/> has not passed.
        ///     2) Associated <see cref="Meeting"/> is open.
        ///     3) <see cref="Meeting"/> does not yet have an associated <see cref="Record"/>.
        /// </remarks>
        public override bool AcceptingResponses =>
            Deadline >= DateTimeOffset.UtcNow
            && Meeting.Status == MeetingStatus.Open
            && Meeting.RecordOfMeeting == null;

        /// <summary>
        /// Gets the <see cref="Meeting"/> the item was raised at.
        /// </summary>
        public override Meeting Meeting => AgendaAgendaItem.AgendaSectionHeader.Agenda.Meeting;
    }
}
