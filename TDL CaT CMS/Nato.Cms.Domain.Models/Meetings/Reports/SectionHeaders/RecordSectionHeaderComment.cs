namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders
{
    /// <summary>
    /// A comment for a <see cref="RecordSectionHeader"/>.
    /// </summary>
    public class RecordSectionHeaderComment : BaseComment
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordSectionHeaderComment"/> class.
        /// </summary>
        /// <param name="id">Database ID for the item.</param>
        public RecordSectionHeaderComment(int id = default(int))
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RecordSectionHeaderComment"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected RecordSectionHeaderComment()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="RecordSectionHeader"/> for the comment.
        /// </summary>
        public virtual RecordSectionHeader RecordSectionHeader { get; set; }
    }
}
