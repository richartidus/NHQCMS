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
    /// Resolves depedency for the <see cref="IGroupRepository"/> interface to the correct implementor for the application
    /// </summary>
    public class GroupRepositoryDependencyResolver:NinjectModule
    {
        /// <summary>
        /// Implementation of the Ninject abstract method
        /// </summary>
        public override void Load()
        {
            Bind<IGroupRepository>().To<GroupRepository>();
        }
    }
}