using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data
{
    /// <summary>
    /// Responsible for constructing repositories that utilise the entity framework
    /// </summary>
    /// <typeparam name="TRepository">Type of repository to build</typeparam>
    public class EntityFrameworkRepositoryFactory<TRepository> where TRepository:EntityFrameworkRepositoryBase, new()
    {
        /// <summary>
        /// Creates a new instance of a repository
        /// </summary>
        /// <param name="connectionName">Name of the Db connection settings in the web config file</param>
        /// <returns></returns>
        public TRepository CreateRepository()
        {          
            //build context
            var contextFactory = new CmsDbContextFactory();
            var context = contextFactory.Create();
            var repository = new TRepository();
            repository.SetDbContext(context);
            return repository;
        }

       
    }
}
