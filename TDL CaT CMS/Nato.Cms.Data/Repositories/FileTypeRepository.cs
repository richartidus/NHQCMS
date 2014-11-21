using Nato.Cms.Data.Repositories.Interfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    public class FileTypeRepository:EntityFrameworkRepositoryBase<FileType,int>,IFileTypeRepository
    {
        public FileTypeRepository(CmsDbContext dbContext) : base(dbContext)
        {
        }
    }
}
