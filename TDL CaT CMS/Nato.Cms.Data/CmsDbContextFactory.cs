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
        public CmsDbContext Create()
        {
            return new CmsDbContext("CmsContext");
        }
    }
}
