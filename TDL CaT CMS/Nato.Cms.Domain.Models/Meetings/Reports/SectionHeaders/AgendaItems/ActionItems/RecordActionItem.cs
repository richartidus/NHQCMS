using System;
using System.Collections.Generic;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems
{
    /// <summary>
    /// A <see cref="BaseActionItem"/> that has been raised within an <see cref="Report"/>.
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
        /// Gets or sets the status of the item.
        /// </summary>
        public RecordActionItemStatus Status { get; set; }
            = RecordActionItemStatus.NotDiscussed;

        /// <summary>
        /// Gets or sets the <see cref="RecordActionItemState"/> of the item.
        /// </summary>
        public RecordActionItemState State { get; set; }
            = RecordActionItemState.Open;

        /// <summary>
        /// Gets or sets the responses received by this item.
        /// </summary>
        public virtual ICollection<RecordActionItemResponse> ActionItemResponses { get; set; }

        /// <summary>
        /// Gets the <see cref="Meeting"/> the item was raised at.
        /// </summary>
        public override Meeting Meeting =>
            ReportAgendaItem.Report_Section_Header.Report.Meeting;

        /// <summary>
        /// Gets a value indicating whether the action item can have responses added to it.
        /// </summary>
        /// <remarks>
        /// - This only checks if the item itself can accept responses. It does not check if the user performing the
        ///   action has permission to respond.
        /// - An action item is accepting responses if:
        ///     1) <see cref="State"/> is open.
        ///     2) <see cref="BaseActionItem.Deadline"/> has not passed.
        ///     3) Associated <see cref="Meeting"/> is open.
        /// </remarks>
        public bool AcceptingResponses =>
            State == RecordActionItemState.Open
            && Deadline >= DateTimeOffset.UtcNow
            && Meeting.Status == MeetingStatus.Open;

        /// <summary>
        /// Gets a value indicating whether item has been discussed.
        /// </summary>
        public bool Discussed => Status == RecordActionItemStatus.Discussed;
    }
}
