namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents a NATO HQ group
    /// </summary>
    public class NhqGroup : Group
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NhqGroup"/> class.
        /// </summary>
        /// <param name="id">The id of the group.</param>
        /// <param name="name">The name of the group.</param>
        public NhqGroup(string name, int id)
            : base(name, id)
        {
        }

        /// <summary>
        /// Represents a NATO HQ group
        /// </summary>
        protected NhqGroup()
        {
        }

        /// <summary>
        /// Query function that determines Whether the group is accepting new submissions
        /// </summary>
        /// <returns>Result of query</returns>
        public override bool AcceptingNewSubmissions()
        {
            return true;
        }
    }
}
