using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    class MovementHistoryRepository:EntityFrameworkRepositoryBase<MovementHistory,int>,IMovementHistoryRepository
    {
        public MovementHistoryRepository(CmsDbContext dbContext) : base(dbContext)
        {
            
        }
    }
}
