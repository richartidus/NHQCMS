namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems
{
    /// <summary>
    /// A comment for a <see cref="RecordAgendaItem"/>.
    /// </summary>
    public class RecordAgendaItemComment : BaseComment
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordAgendaItemComment"/> class.
        /// </summary>
        /// <param name="id">Database ID for the item.</param>
        public RecordAgendaItemComment(int id = default(int))
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RecordAgendaItemComment"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected RecordAgendaItemComment()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="RecordAgendaItem"/> for the comment.
        /// </summary>
        public virtual RecordAgendaItem RecordAgendaItem { get; set; }
    }
}
