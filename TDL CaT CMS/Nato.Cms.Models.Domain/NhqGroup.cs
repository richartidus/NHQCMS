namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a NATO Head Quarters group
    /// </summary>
    public class NhqGroup : Group
    {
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
