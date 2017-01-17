using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions
{
    /// <summary>
    /// A comment for a <see cref="RecordAction"/>.
    /// </summary>
    public class RecordActionComment : BaseComment
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordActionComment"/> class.
        /// </summary>
        /// <param name="id">Database ID for the item.</param>
        public RecordActionComment(int id = default(int))
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RecordActionComment"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected RecordActionComment()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="RecordAction"/> for the comment.
        /// </summary>
        public virtual RecordAction RecordAction { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="RecordActionItem"/> associated to the comment.
        /// </summary>
        public virtual RecordActionItem RecordActionItem { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="AgendaItemElementState"/> of the <see cref="RecordActionItem"/> when it was associated to the comment.
        /// </summary>
        public AgendaItemElementState RecordActionItemState { get; set; }
            = AgendaItemElementState.Open;

        /// <summary>
        /// Gets the positional context (<see cref="RecordAction"/>) the comment belongs to.
        /// </summary>
        public override IDataStoreEntity PositionContext => RecordAction;
    }
}
