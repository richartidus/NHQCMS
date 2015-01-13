using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data.Repositories.RepositoryInterfaces
{
    /// <summary>
    /// Additional functionality that group repository must implement over a <see cref="IBasicRepository"/>
    /// </summary>
    public interface IGroupRepository:IBasicRepository<Group,int>
    {

    }
}
