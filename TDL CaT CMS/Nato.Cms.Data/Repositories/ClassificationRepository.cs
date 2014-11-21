using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Repository for the Classification model
    /// </summary>
    public class ClassificationRepository : EntityFrameworkRepositoryBase<Classification, int>, IClassificationRepository
    {
        public ClassificationRepository(CmsDbContext dbContext) : base(dbContext)
        {
        }
    }
}
