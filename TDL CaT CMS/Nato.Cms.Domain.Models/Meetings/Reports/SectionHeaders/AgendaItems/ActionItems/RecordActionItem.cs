using System.Collections.Generic;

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
        /// Gets or sets the ID of the <see cref="ReportAgendaItem"/> this item belongs to.
        /// </summary>
        /// <remarks>Used for column annotations only.</remarks>
        public int ReportAgendaItemId { get; protected set; }

        /// <summary>
        /// Gets or sets the <see cref="ReportAgendaItem"/> the item was raised against.
        /// </summary>
        public virtual ReportAgendaItem ReportAgendaItem { get; set; }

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
