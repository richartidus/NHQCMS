namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Group of related change proposal documents
    /// </summary>
    public class MultiDocumentGroup : ChangeProposalGroupBase
    {
        /// <summary>
        /// EF constructor
        /// </summary>
        protected MultiDocumentGroup()
            : base()
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="number"></param>
        public MultiDocumentGroup(Group group, int number)
            : base(group, number)
        {
        }
    }
}
