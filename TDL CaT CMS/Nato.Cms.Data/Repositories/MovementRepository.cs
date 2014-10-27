using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    class MovementRepository:EntityFrameworkRepositoryBase<Movement,int>,IMovementRepository
    {
        public MovementRepository(CmsDbContext dbContext) : base(dbContext)
        {
            
        }
    }
}
