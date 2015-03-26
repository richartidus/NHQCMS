using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data.Repositories
{
    public class HomeGroupLinkModelRepository : EntityFrameworkRepositoryBase<HomeGroupLinkModel, int>, IHomeGroupLinkRepository
    {
        public HomeGroupLinkModelRepository(CmsDbContext context) : base(context) { }
    }
}
