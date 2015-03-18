using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    public class MovementHistoryRepository:EntityFrameworkRepositoryBase<MovementHistory>,IMovementHistoryRepository
    {
        public MovementHistoryRepository(CmsDbContext dbContext) : base(dbContext)
        {
            
        }
    }
}
