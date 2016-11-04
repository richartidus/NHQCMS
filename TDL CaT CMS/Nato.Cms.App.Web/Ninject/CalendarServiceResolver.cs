using Nato.Cms.Domain.Services.SharePointServices.CalendarServices;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Resolved dependency between <see cref="ICalendarService"/> and <see cref="CalendarService"/>.
    /// </summary>
    public class CalendarServiceResolver : NinjectModule
    {
        /// <summary>
        /// Sets up the binding between the interface and the implementation.
        /// </summary>
        public override void Load()
        {
            Bind<ICalendarService>().To<CalendarService>();
        }
    }
}