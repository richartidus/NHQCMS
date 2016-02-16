namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a NATO HQ group
    /// </summary>
    public class NhqGroup : Group
    {
        /// <summary>
        /// Represents a NATO HQ group
        /// </summary>
        protected NhqGroup()
        {
        }

        /// <summary>
        /// Represents a NATO HQ group
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        public NhqGroup(int id, string name)
            : base(id, name)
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
