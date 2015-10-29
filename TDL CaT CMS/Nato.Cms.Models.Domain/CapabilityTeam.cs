
namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a capability team within the CMS
    /// </summary>
    public class CapabilityTeam : Group
    {
        /// <summary>
        /// Constructor for EF
        /// </summary>
        protected CapabilityTeam()
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="name">Name of the group</param>
        public CapabilityTeam(string name) : base(name)
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="id">Id of the object</param>
        /// <param name="name">Name of the group</param>
        public CapabilityTeam(int id, string name)
            : base(id, name)
        {
        }
    }
}
