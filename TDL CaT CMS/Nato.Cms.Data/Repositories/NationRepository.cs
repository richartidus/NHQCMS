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
    /// Repository for nations
    /// </summary>
    public class NationRepository:EntityFrameworkRepository<Nation,int>
    {

        /// <summary>
        /// Database context
        /// </summary>
        /// <param name="context">Context to the database</param>
        private NationRepository(DbContext context):base(context)
        {}

        
        /// <summary>
        /// Creates a new nation repository
        /// </summary>
        /// <param name="connectionString"></param>
        /// <returns></returns>
        public static NationRepository Create(SqlConnection connection)
        {           
            var context = new CmsDbContext(connection,true);
            var repository = new NationRepository(context);
            return repository;
        }      
    }
}
