using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories.RepositoryInterfaces
{
    public interface IFileBaseRepository:IBasicRepository<FileBase,int>
    {
        IEnumerable<TFile> Get<TFile>(bool includeArchive = false) where TFile : FileBase;

        TFile Get<TFile>(int id) where TFile : FileBase;

        IEnumerable<TFile> Get<TFile>(Expression<Func<TFile, bool>> filter, bool includeArchived = false) where TFile : FileBase;
    }
}
