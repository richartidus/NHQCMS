using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data.Repositories.RepositoryInterfaces
{
    /// <summary>
    /// Additional functionality that group repository must implement over a <see cref="IRepository{TEntity}"/>
    /// </summary>
    public interface IGroupRepository:IRepository<Group>
    {

    }
}
