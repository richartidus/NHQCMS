using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    public class FileBaseRepository:EntityFrameworkRepositoryBase<File,int>,IFileBaseRepository
    {
        public FileBaseRepository(CmsDbContext dbContext) : base(dbContext)
        {
        }

        public IEnumerable<TFile> Get<TFile>(bool includeArchive = false) where TFile : File
        {
            return m_DbContext.Set<TFile>().Where(f => f.Archived.Equals(includeArchive)).ToList();
        }

        public TFile Get<TFile>(int id) where TFile : File
        {
            File file = base.Get(id);
            return (TFile) file;
        }

        public IEnumerable<TFile> Get<TFile>(Expression<Func<TFile, bool>> filter, bool includeArchived = false) where TFile : File
        {
            return m_DbContext.Set<TFile>().Where(filter).Where(f => f.Archived.Equals(includeArchived)).ToList();
        }
    }
}
