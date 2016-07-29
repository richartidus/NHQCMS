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
        /// Gets or sets the ID of the <see cref="AgendaItem"/> this item belongs to.
        /// </summary>
        /// <remarks>Used for column annotations only.</remarks>
        public int AgendaItemId { get; protected set; }

        /// <summary>
        /// Gets or sets the <see cref="AgendaItem"/> the item was raised against.
        /// </summary>
        public virtual AgendaItem AgendaItem { get; set; }

        /// <summary>
        /// Gets the <see cref="Meeting"/> the item was raised at.
        /// </summary>
        protected override Meeting Meeting => AgendaItem.Section_Header.Meeting;
    }
}
