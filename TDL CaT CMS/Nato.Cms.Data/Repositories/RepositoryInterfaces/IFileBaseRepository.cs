using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories.RepositoryInterfaces
{
    public interface IFileBaseRepository:IBasicRepository<File,int>
    {
        IEnumerable<TFile> Get<TFile>(bool includeArchive = false) where TFile : File;

        TFile Get<TFile>(int id) where TFile : File;

        IEnumerable<TFile> Get<TFile>(Expression<Func<TFile, bool>> filter, bool includeArchived = false) where TFile : File;
    }
}
