using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data.Repositories.RepositoryInterfaces
{
    public class ActionItemNationsRepository : EntityFrameworkRepositoryBase<ActionItemNations, int>, IActionItemNationsRepository
    {
        public ActionItemNationsRepository(CmsDbContext dbContext) : base(dbContext)
        {

        }
    }
}
