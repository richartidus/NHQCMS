using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Resolves <see cref="INatoAgencyRepository"/> to concrete implementation
    /// </summary>
    public class NatoAgencyRepositoryDependancyResolver : NinjectModule
    {
        public override void Load()
        {
            Bind<INatoAgencyRepository>().To<NatoAgencyRepository>();
        }
    }
}