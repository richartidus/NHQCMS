using Nato.Cms.Data.Repositories;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Ninject.Modules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Resolves configuration item edition dependancy
    /// </summary>
    public class ConfigurationItemEditionRepositoryDependancyResolver:NinjectModule
    {
        public override void Load()
        {
            Bind<IConfigurationItemEditionRepository>().To<ConfigurationItemEditionRepository>();
        }
    }
}