namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References
{
    /// <summary>
    /// Model for the References in the Meeting Management Module.
    /// </summary>
    public class AgendaReference : BaseReference
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaReference"/> class.
        /// </summary>
        /// <param name="id">Database ID for the reference.</param>
        public AgendaReference(int id = default(int))
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaReference"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected AgendaReference()
        {
        }

        /// <summary>
        /// Gets the <see cref="Meeting"/> the reference was added to.
        /// </summary>
        public override Meeting Meeting => AgendaAgendaItem.AgendaSectionHeader.Agenda.Meeting;

        /// <summary>
        /// Gets or sets the <see cref="AgendaItems.AgendaAgendaItem"/> the reference was added to.
        /// </summary>
        public virtual AgendaAgendaItem AgendaAgendaItem { get; set; }

        /// <summary>
        /// Gets the positional context (<see cref="AgendaAgendaItem"/>) the reference belongs to.
        /// </summary>
        public override IDataStoreEntity PositionContext => AgendaAgendaItem;
    }
}
