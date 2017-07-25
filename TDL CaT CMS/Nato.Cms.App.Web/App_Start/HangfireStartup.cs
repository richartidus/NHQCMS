using Hangfire;
using Microsoft.Owin;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Owin;

[assembly: OwinStartup(typeof(Nato.Cms.App.Web.App_Start.HangfireStartup))]

namespace Nato.Cms.App.Web.App_Start
{
    /// <summary>
    /// Initialises the <see cref="Hangfire"/> background task runner.
    /// </summary>
    public class HangfireStartup
    {
        /// <summary>
        /// Configures <see cref="Hangfire"/> and background jobs.
        /// </summary>
        /// <param name="app">Application to configure against.</param>
        /// <remarks>
        /// Hangfire settings are set in <see cref="MvcApplication.ConfigureHangfire"/> so the Ninject kernel can be
        /// passed in.
        /// </remarks>
        public void Configuration(IAppBuilder app)
        {
            // Initialise a server to run jobs on, and then initialise the dashboard.
            app
                .UseHangfireServer()
                .UseHangfireDashboard("/Hangfire", new DashboardOptions { AppPath = null, Authorization = new[] { new RequireSuperUserHangfireFilter() } });

            // Check and handle elapsed configurations every minute.
            RecurringJob.AddOrUpdate<ICollaborationService>(
                (collaborationService) =>
                collaborationService.EndElapsedCollaborations(), Cron.Minutely);
        }
    }
}
