using Nato.Cms.Models.Domain;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Repository for Nation Entity
    /// </summary>
    public class NationRepository:EntityFrameworkRepositoryBase<Nation,int>,INationRepository
    {

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="dbContext">Db context of repository will use</param>
        public NationRepository(CmsDbContext dbContext):base(dbContext)
        {

        }


    }
}
