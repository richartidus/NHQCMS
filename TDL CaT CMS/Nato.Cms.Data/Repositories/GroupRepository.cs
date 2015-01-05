using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Repository for the <see cref="Group"/> entity
    /// </summary>
    public class GroupRepository : EntityFrameworkRepositoryBase<Group, int>, IGroupRepository
    {
        /// <summary>
        ///Constructor 
        /// </summary>
        /// <param name="dbContext">Db context of repository will use</param>
        public GroupRepository(CmsDbContext dbContext):base(dbContext)
        {

        }

    }
}
