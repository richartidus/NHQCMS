using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data.Repositories.RepositoryInterfaces
{
    /// <summary>
    /// Additional functionality a repository must implement over the basic repository
    /// </summary>
    public interface IConfigurationItemRepository:IBasicRepository<ConfigurationItem,int>
    {
    }
}
