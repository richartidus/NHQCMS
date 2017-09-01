using System;
using System.Web.Hosting;
using Hangfire;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Ninject;

namespace Nato.Cms.App.Web.App_Start
{
    /// <summary>
    /// Bootstrap Hangfire to always run in the background.
    /// </summary>
    /// <remarks>See http://docs.hangfire.io/en/latest/deployment-to-production/making-aspnet-app-always-running.html for details.</remarks>
    public class HangfireBootstrapper : IRegisteredObject, IDisposable
    {
        public static readonly HangfireBootstrapper Instance = new HangfireBootstrapper();

        private readonly object _lockObject = new object();
        private bool _started;

        private BackgroundJobServer _backgroundJobServer;

        private HangfireBootstrapper()
        {
        }

        public void Start()
        {
            lock (_lockObject)
            {
                if (_started == false)
                {
                    _started = true;

                    HostingEnvironment.RegisterObject(this);

                    ConfigureHangfire();

                    _backgroundJobServer = new BackgroundJobServer();
                }
            }
        }

        public void Stop()
        {
            lock (_lockObject)
            {
                if(_backgroundJobServer != null)
                {
                    _backgroundJobServer.Dispose();
                }

                HostingEnvironment.UnregisterObject(this);
            }
        }

        void IRegisteredObject.Stop(bool immediate)
        {
            Stop();
        }

        /// <summary>
        /// Configures the settings for Hangfire.
        /// </summary>
        /// <remarks>Hangfire is OWIN based and is actually started in <see cref="HangfireDashboardStartup"/>.</remarks>
        private void ConfigureHangfire()
        {
            // Store job configuration in CMS database.
            GlobalConfiguration.Configuration.UseSqlServerStorage("CmsContext");

            // Create a unique Ninject kernel for Hangfire, since it's can't use request based scopes used by the
            // standard kernel.
            var hangfireKernel = new StandardKernel();

            hangfireKernel.Load(typeof(HangfireBootstrapper).Assembly);
            hangfireKernel.Bind<CmsDbContext>()
                .ToSelf()
                .InThreadScope()
                .WithConstructorArgument("CmsContext");

            // Assign the kernel to Hangfire.
            GlobalConfiguration.Configuration.UseNinjectActivator(hangfireKernel);

            // Check and handle elapsed configurations every minute.
            RecurringJob.AddOrUpdate<ICollaborationService>(
                (collaborationService) =>
                collaborationService.EndElapsedCollaborations(), Cron.Minutely);
        }

        public void Dispose()
        {
            _backgroundJobServer?.Dispose();
        }
    }
}