using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Handlers;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Resolved dependency between <see cref="ICalendarHandler"/> and <see cref="SharePointCalendarHandler"/>.
    /// </summary>
    public class CalendarHandlerResolver : NinjectModule
    {
        /// <summary>
        /// Sets up the binding between the interface and the implementation.
        /// </summary>
        public override void Load()
        {
            Bind<ICalendarHandler>().To<SharePointCalendarHandler>();
        }
    }
}