using Nato.Cms.Data.Repositories;
using Ninject.Modules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Ninject
{
    public class CommunityRepositoryDependancyResolver : NinjectModule
    {
        public override void Load()
        {
            Bind<ICommunityRepository>().To<CommunityRepository>().WithConstructorArgument("CmsContext");
        }
    }
}