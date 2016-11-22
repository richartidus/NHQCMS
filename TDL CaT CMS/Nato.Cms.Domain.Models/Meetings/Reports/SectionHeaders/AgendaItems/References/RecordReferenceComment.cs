namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References
{
    /// <summary>
    /// A comment for a <see cref="RecordReference"/>.
    /// </summary>
    public class RecordReferenceComment : BaseComment
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordReferenceComment"/> class.
        /// </summary>
        /// <param name="id">Database ID for the item.</param>
        public RecordReferenceComment(int id = default(int))
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RecordReferenceComment"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected RecordReferenceComment()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="RecordReference"/> for the comment.
        /// </summary>
        public virtual RecordReference RecordReference { get; set; }
    }
}
