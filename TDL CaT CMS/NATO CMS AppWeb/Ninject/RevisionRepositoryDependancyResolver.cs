using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    public class RevisionRepositoryDependancyResolver : NinjectModule
    {
        public override void Load()
        {
            Bind<IRevisionRepository
                >().To<RevisionRepository>();
        }
    }
}