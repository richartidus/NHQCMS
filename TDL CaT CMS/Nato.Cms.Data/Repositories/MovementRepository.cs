using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    public class MovementRepository:EntityFrameworkRepositoryBase<Movement,int>,IMovementRepository
    {
        public MovementRepository(CmsDbContext dbContext) : base(dbContext)
        {
            
        }
    }
}
