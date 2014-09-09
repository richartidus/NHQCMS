using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Repository for the Membership model
    /// </summary>
    public class MembershipRepository : EntityFrameworkRepositoryBase<Membership, int>, IMembershipRepository
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="connectionStringName">Name of the connection string in the config file</param>
        public MembershipRepository(string connectionStringName) : base(connectionStringName) { }
    }
}
