using Nato.Cms.Domain.Services.SharePointServices.CalendarServices;
using Ninject;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Resolved dependency between <see cref="ISharePointCalendarService"/> and <see cref="SharePointCalendarService"/>.
    /// </summary>
    public class SharePointCalendarServiceResolver : NinjectModule
    {
        /// <summary>
        /// Sets up the binding between the interface and the implementation.
        /// </summary>
        public override void Load()
        {
            var kernel = new StandardKernel();
            var sharePointWebServiceResolver = new SharePointWebServiceDependancyResolver();

            Bind<ISharePointCalendarService>().To<SharePointCalendarService>();
        }
    }
}