using Nato.Cms.Data.NTDLIP.Repositiories.Interfaces;
using Nato.Cms.Models.Domain.NTDLIP;

namespace Nato.Cms.Data.NTDLIP.Repositiories
{
    public class CategoryRepository : EntityFrameworkRepositoryBase<DataLinkCategory, int>, ICategoryRepository
    {
        public CategoryRepository(CmsDbContext dbContext) : base(dbContext)
        {

        }
    }
}
