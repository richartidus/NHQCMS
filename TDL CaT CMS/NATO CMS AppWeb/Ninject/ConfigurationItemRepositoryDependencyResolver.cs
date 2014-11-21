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
    /// Resolves dependenct injection for <see cref="IConfigurationItemRepository"/> interface
    /// </summary>
    public class ConfigurationItemRepositoryDependencyResolver:NinjectModule
    {
        public override void Load()
        {
            Bind<IConfigurationItemRepository>().To<ConfigurationItemRepository>();
        }
    }
}