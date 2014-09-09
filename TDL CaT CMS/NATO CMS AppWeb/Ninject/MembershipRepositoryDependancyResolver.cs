using Nato.Cms.Data.Repositories;
using Ninject.Modules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Ninject
{
    public class MembershipRepositoryDependancyResolver : NinjectModule
    {
        public override void Load()
        {
            Bind<IMembershipRepository>().To<MembershipRepository>().WithConstructorArgument("CmsContext");
        }
    }
}