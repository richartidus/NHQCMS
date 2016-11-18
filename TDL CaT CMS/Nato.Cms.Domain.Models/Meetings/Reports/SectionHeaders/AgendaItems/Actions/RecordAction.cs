using System.Collections.Generic;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions
{
    /// <summary>
    /// A <see cref="RecordAction"/> that has been raised within an <see cref="Record"/>.
    /// </summary>
    public class RecordAction : BaseAction
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordAction"/> class.
        /// </summary>
        /// <param name="id">Database ID for the action.</param>
        public RecordAction(int id = default(int))
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RecordAction"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected RecordAction()
        {
        }

        /// <summary>
        /// Gets the <see cref="Meeting"/> the action was raised at.
        /// </summary>
        public override Meeting Meeting => RecordAgendaItem.RecordSectionHeader.Record.Meeting;

        /// <summary>
        /// Gets or sets the status of the action.
        /// </summary>
        public DiscussionStatus Status { get; set; }
            = DiscussionStatus.NotDiscussed;

        /// <summary>
        /// Gets or sets the <see cref="AgendaItemElementState"/> of the action.
        /// </summary>
        public AgendaItemElementState State { get; set; }
            = AgendaItemElementState.Open;

        /// <summary>
        /// Gets or sets the <see cref="RecordAgendaItem"/> the action was raised against.
        /// </summary>
        public virtual RecordAgendaItem RecordAgendaItem { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="RecordActionItem"/> the action was raised against.
        /// </summary>
        public virtual RecordActionItem RecordActionItem { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="RecordActionItem"/>s associated to the action.
        /// </summary>
        public virtual ICollection<RecordActionItem> RecordActionItems { get; set; }
            = new List<RecordActionItem>();

        /// <summary>
        /// Gets or sets the <see cref="RecordActionComment"/>s associated to the <see cref="RecordAction"/>.
        /// </summary>
        public virtual ICollection<RecordActionComment> Comments { get; set; }
            = new List<RecordActionComment>();

        /// <summary>
        /// Gets the positional context (<see cref="ReportAgendaItem"/>) the action belongs to.
        /// </summary>
        public override IDataStoreEntity PositionContext => ReportAgendaItem;

        /// <summary>
        /// Gets a value indicating whether item has been discussed.
        /// </summary>
        public bool Discussed => Status == DiscussionStatus.Discussed;
    }
}
