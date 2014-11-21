using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Repository for the Account model
    /// </summary>
    public class AccountRepository : EntityFrameworkRepositoryBase<Account, int>, IAccountRepository
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="dbContext">Name of the connection string in the config file</param>
        public AccountRepository(CmsDbContext dbContext) : base(dbContext) { }
    }
}
