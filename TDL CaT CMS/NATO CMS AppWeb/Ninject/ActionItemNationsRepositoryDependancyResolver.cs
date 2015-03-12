using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Ninject.Modules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Ninject
{
    public class ActionItemNationsRepositoryDependancyResolver : NinjectModule
    {
        public override void Load()
        {
            Bind<IActionItemNationsRepository>().To<ActionItemNationsRepository>();
        }
    }
}