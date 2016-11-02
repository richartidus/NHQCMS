namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems
{
    /// <summary>
    /// Base class for child elements of an <see cref="AgendaAgendaItem"/> or <see cref="ReportAgendaItem"/>.
    /// </summary>
    /// <typeparam name="T">Type of child element.</typeparam>
    public abstract class BaseAgendaItemElement<T> : DataStoreEntityBase
        where T : BaseAgendaItemElement<T>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BaseAgendaItemElement{T}"/> class.
        /// </summary>
        /// <param name="id">Database ID for the Action Item.</param>
        protected BaseAgendaItemElement(int id = default(int))
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseAgendaItemElement{T}"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected BaseAgendaItemElement()
        {
        }

        /// <summary>
        /// Gets the <see cref="Meeting"/> this instance of the item belongs to.
        /// </summary>
        /// <remarks>
        /// Abstract since child classes navigate back to the <see cref="Meeting"/> in different ways.
        /// </remarks>
        public abstract Meeting Meeting { get; }

        /// <summary>
        /// Gets or sets the <see cref="BaseAgendaItemElement{T}"/> that this item carried over.
        /// </summary>
        public virtual T CarriedOverFrom { get; set; }

        /// <summary>
        /// Gets a value indicating whether this instance of the item is the initial raising of the item.
        /// </summary>
        /// <remarks>
        /// Used to determine if this is the initial raising of the item (i.e. this is a newly raised item) or if the
        /// item is a copy of an item from an earlier item.
        /// </remarks>
        public bool IsInitialRaising => Meeting.Id == GetMeetingRaisedAt().Id;

        /// <summary>
        /// Gets or sets the <see cref="Meeting"/> the item was originally raised at.
        /// </summary>
        /// <returns><see cref="Meeting"/> originally raised at.</returns>
        public Meeting GetMeetingRaisedAt()
        {
            var meetingRaisedAt = Meeting;

            if (CarriedOverFrom != null)
            {
                meetingRaisedAt = CarriedOverFrom.GetMeetingRaisedAt();
            }

            return meetingRaisedAt;
        }
    }
}
