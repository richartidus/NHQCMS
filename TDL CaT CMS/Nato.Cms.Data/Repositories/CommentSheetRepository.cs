using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    public class CommentSheetRepository : EntityFrameworkRepositoryBase<CommentSheet,int>,ICommentSheetRepository
    {
        public CommentSheetRepository(CmsDbContext dbContext) : base(dbContext)
        {
            
        }
    }
}
