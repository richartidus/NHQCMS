using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Temporary repository while document models are modified
    /// </summary>
    /// <remarks>Don't count on this being here for long</remarks>
    public class RevisionRepository:EntityFrameworkRepositoryBase<Revision,int>,IRevisionRepository
    {

        public RevisionRepository(CmsDbContext context) : base(context)
        {
        }

    }
}
