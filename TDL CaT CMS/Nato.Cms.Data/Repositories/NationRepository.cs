using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Repository for Nation Entity
    /// </summary>
    public class NationRepository:EntityFrameworkRepositoryBase<Nation>
    {

        /// <summary>
        /// Repository for Nations
        /// </summary>
        /// <param name="context">Context to the database repository will use</param>
        internal NationRepository(CmsDbContext context):base(context)
        {}

        
        /// <summary>
        /// Creates a new nation repository
        /// </summary>
        /// <param name="connectionString"></param>
        /// <returns></returns>
        public static NationRepository Create(string connectionName)
        {           
            var context = new CmsDbContext(connectionName);
            var repository = new NationRepository(context);
            return repository;
        }      
    }
}
