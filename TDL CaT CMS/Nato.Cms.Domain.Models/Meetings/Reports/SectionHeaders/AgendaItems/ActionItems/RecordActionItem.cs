using System;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems
{
    /// <summary>
    /// A <see cref="BaseActionItem"/> that has been raised within an <see cref="Record"/>.
    /// </summary>
    public class RecordActionItem : BaseActionItem
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordActionItem"/> class.
        /// </summary>
        /// <param name="id">Database ID for the item.</param>
        public RecordActionItem(int id = default(int))
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RecordActionItem"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected RecordActionItem()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="ReportAgendaItem"/> the item was raised against.
        /// </summary>
        public virtual ReportAgendaItem ReportAgendaItem { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="RecordAction"/> the item was raised against.
        /// </summary>
        public virtual RecordAction RecordAction { get; set; }

        /// <summary>
        /// Gets or sets the status of the item.
        /// </summary>
        public DiscussionStatus Status { get; set; }
            = DiscussionStatus.NotDiscussed;

        /// <summary>
        /// Gets or sets the <see cref="AgendaItemElementState"/> of the item.
        /// </summary>
        public AgendaItemElementState State { get; set; }
            = AgendaItemElementState.Open;

        /// <summary>
        /// Gets the <see cref="Meeting"/> the item was raised at.
        /// </summary>
        public override Meeting Meeting => ReportAgendaItem.Report_Section_Header.Report.Meeting;

        /// <summary>
        /// Gets a value indicating whether the action item can have responses added to it.
        /// </summary>
        /// <remarks>
        /// - This only checks if the item itself can accept responses. It does not check if the user performing the
        ///   action has permission to respond.
        /// - A record action item is accepting responses if:
        ///     1) <see cref="State"/> is open.
        ///     2) <see cref="BaseActionItem.Deadline"/> has not passed.
        ///     3) Associated <see cref="Meeting"/> is open.
        /// </remarks>
        public override bool AcceptingResponses =>
            State == AgendaItemElementState.Open
            && Deadline >= DateTimeOffset.UtcNow
            && Meeting.Status == MeetingStatus.Open;

        /// <summary>
        /// Gets a value indicating whether item has been discussed.
        /// </summary>
        public bool Discussed => Status == DiscussionStatus.Discussed;
    }
}
