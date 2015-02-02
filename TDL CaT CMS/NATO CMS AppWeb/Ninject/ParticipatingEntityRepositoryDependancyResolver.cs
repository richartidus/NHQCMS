using Nato.Cms.Data.Repositories;
using Ninject.Modules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Ninject dependancy resolver for IParicipatingEntityRepository references
    /// </summary>
    public class ParticipatingEntityRepositoryDependancyResolver : NinjectModule
    {
        public override void Load()
        {
            Bind<IParticipatingEntityRepository>().To<ParticipatingEntityRepository>();
        }
    }
}