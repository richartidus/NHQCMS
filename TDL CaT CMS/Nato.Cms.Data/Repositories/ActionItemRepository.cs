using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data.Repositories
{
    public class ActionItemRepository : EntityFrameworkRepositoryBase<ActionItem, int>, IActionItemRepository
    {
        public ActionItemRepository(CmsDbContext dbContext) : base(dbContext)
        {

        }
    }
}
