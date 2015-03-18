using Nato.Cms.Data.Repositories;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Resolves dependancy injection for the ReportReferences.
    /// </summary>
    public class ReportActionsDependancyResolver : NinjectModule
    {
        public override void Load()
        {
            Bind<IReportActionsRepository>().To<ReportActionsRepository>();
        }
    }
}
