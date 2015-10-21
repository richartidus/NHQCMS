using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data
{
    /// <summary>
    /// Factory for building the CmsDbcontext Factory
    /// </summary>
    public class CmsDbContextFactory:IDbContextFactory<CmsDbContext>
    {
        /// <summary>
        /// Standard implementation. Hardwired and only used for building 
        /// </summary>
        /// <returns></returns>
        public CmsDbContext Create()
        {
            //TODO: Resolve the hardwiring forced by the migrations
            return Create("name=CmsContext");
        }

        /// <summary>
        /// Creates a new context with the supplied connection name
        /// </summary>
        /// <param name="connectionStringName"></param>
        /// <returns></returns>
        public CmsDbContext Create(string connectionStringName)
        {
            return new CmsDbContext(connectionStringName);
        }
    }
}
