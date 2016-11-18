using System.Collections.Generic;

namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References
{
    /// <summary>
    /// Object representation of a Reference.
    /// A Reference belongs to an Agenda Item.
    /// </summary>
    public class RecordReference : BaseReference
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordReference"/> class.
        /// </summary>
        /// <param name="id">Database ID for the action.</param>
        public RecordReference(int id = default(int))
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RecordReference"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected RecordReference()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="AgendaItemElementState"/> of the reference.
        /// </summary>
        public AgendaItemElementState State { get; set; }
            = AgendaItemElementState.Open;

        /// <summary>
        /// Gets the <see cref="Meeting"/> the reference was added to.
        /// </summary>
        public override Meeting Meeting => RecordAgendaItem.RecordSectionHeader.Record.Meeting;

        /// <summary>
        /// Gets or sets the <see cref="AgendaItems.RecordAgendaItem"/> the reference was added to.
        /// </summary>
        public virtual RecordAgendaItem RecordAgendaItem { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="RecordReferenceComment"/>s associated to the <see cref="RecordReference"/>.
        /// </summary>
        public virtual ICollection<RecordReferenceComment> Comments { get; set; }
            = new List<RecordReferenceComment>();
        public virtual ReportAgendaItem RecordAgendaItem { get; set; }

        /// <summary>
        /// Gets the positional context (<see cref="ReportAgendaItem"/>) the reference belongs to.
        /// </summary>
        public override IDataStoreEntity PositionContext => RecordAgendaItem;
    }
}
