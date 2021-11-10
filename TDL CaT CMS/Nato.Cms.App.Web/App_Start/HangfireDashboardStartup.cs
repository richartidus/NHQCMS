using Hangfire;
using Microsoft.Owin;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Hangfire;
using Owin;

[assembly: OwinStartup(typeof(Nato.Cms.App.Web.App_Start.HangfireDashboardStartup))]

namespace Nato.Cms.App.Web.App_Start
{
    /// <summary>
    /// Initialises the dashboard for the <see cref="Hangfire"/> background task runner.
    /// </summary>
    /// <remarks>Configuration of Hangfire itself is done in <see cref="HangfireBootstrapper"/>.</remarks>
    public class HangfireDashboardStartup
    {
        /// <summary>
        /// Configures <see cref="Hangfire"/> dashboard.
        /// </summary>
        /// <param name="app">Application to configure against.</param>
        public void Configuration(IAppBuilder app)
        {
            // Initialise Hangfire dashboard.
            app.UseHangfireDashboard(
                "/Hangfire",
                new DashboardOptions { AppPath = null, Authorization = new[] { new RequireSuperUserHangfireFilter() } },
                JobStorage.Current,
                new MvcAntiforgeryToken());
        }
    }
}
