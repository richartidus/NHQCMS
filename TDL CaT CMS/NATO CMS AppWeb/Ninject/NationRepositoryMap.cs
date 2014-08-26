using Nato.Cms.Data;
using Nato.Cms.Data.Repositories;
using Ninject.Modules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Resolves the dependency injection for the nation repository for the project
    /// </summary>
    public class NationRepositoryMap:NinjectModule
    {
        public override void Load()
        {
            Bind<INationRepository>().To<NationRepository>().WithConstructorArgument("CmsContext");             
        }
    }
}