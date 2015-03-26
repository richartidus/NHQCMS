using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Ninject.Modules;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;

namespace Nato.Cms.App.Web.Ninject
{
    public class HomeGroupLinkRepositoryDependancyResolver:NinjectModule
    {
        public override void Load()
        {
            Bind<IHomeGroupLinkRepository>().To<HomeGroupLinkModelRepository>();
        }
    }
}