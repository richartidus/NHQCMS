using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.MeetingServices.ReportServices.SectionHeaderServices.AgendaItemServices;
using Ninject;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Resolved dependency between <see cref="IReportAgendaItemService"/> and <see cref="ReportAgendaItemService"/>.
    /// </summary>
    public class ReportAgendaItemServiceResolver : NinjectModule
    {
        /// <summary>
        /// Sets up the binding between the interface and implementation.
        /// </summary>
        public override void Load()
        {
            var kernel = new StandardKernel();

            kernel.Bind<CmsDbContext>().To<CmsDbContext>().InTransientScope().WithConstructorArgument("CmsContext");
            var cmsContext = kernel.Get<CmsDbContext>();
            var unitOfWork = new UnitOfWork(cmsContext);

            Bind<IReportAgendaItemService>().ToMethod(ninjectContext => new ReportAgendaItemService(unitOfWork));
        }
    }
}
