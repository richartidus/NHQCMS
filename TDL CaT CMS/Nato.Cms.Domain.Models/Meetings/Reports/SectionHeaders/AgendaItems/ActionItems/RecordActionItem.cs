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
        /// Gets or sets the <see cref="RecordActionItemState"/> of the item.
        /// </summary>
        public RecordActionItemState State { get; set; }
            = RecordActionItemState.Open;

        /// <summary>
        /// Gets or sets the responses received by this item.
        /// </summary>
        public virtual ICollection<ActionItemResponse> ActionItemResponses { get; set; }

        /// <summary>
        /// Gets the <see cref="Meeting"/> the item was raised at.
        /// </summary>
        public override Meeting Meeting =>
            ReportAgendaItem.Report_Section_Header.Report.Meeting;
    }
}
