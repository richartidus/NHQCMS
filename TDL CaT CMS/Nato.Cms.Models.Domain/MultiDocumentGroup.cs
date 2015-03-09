namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Group of related change proposal documents
    /// </summary>
    public class MultiDocumentGroup:ChangeProposalGroupBase
    {
        /// <summary>
        /// EF constructor
        /// </summary>
        protected MultiDocumentGroup() : this(0)
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="groupNumber"></param>
        public MultiDocumentGroup(int groupNumber) : base(groupNumber) { }
    }
}
