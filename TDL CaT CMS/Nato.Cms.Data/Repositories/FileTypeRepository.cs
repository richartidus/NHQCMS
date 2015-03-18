using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    public class FileTypeRepository:EntityFrameworkRepositoryBase<FileType>,IFileTypeRepository
    {
        public FileTypeRepository(CmsDbContext dbContext) : base(dbContext)
        {
        }
    }
}
