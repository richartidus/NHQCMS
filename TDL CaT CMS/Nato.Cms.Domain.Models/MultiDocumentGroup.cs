namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Group of related change proposal documents
    /// </summary>
    public class MultiDocumentGroup : ChangeProposalGroupBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MultiDocumentGroup"/> class.
        /// </summary>
        /// <remarks>Entity Framework constructor.</remarks>
        protected MultiDocumentGroup()
            : base()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MultiDocumentGroup"/> class.
        /// </summary>
        /// <param name="number"></param>
        public MultiDocumentGroup(Group group, int number)
            : base(group, number)
        {
        }
    }
}
