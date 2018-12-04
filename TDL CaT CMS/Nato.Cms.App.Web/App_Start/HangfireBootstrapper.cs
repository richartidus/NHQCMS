using System;
using System.Web.Configuration;
using System.Web.Hosting;
using Hangfire;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Logging;
using Nato.Cms.SharePoint;
using Ninject;

namespace Nato.Cms.App.Web.App_Start
{
    /// <summary>
    /// Bootstrap Hangfire to always run in the background.
    /// </summary>
    /// <remarks>See http://docs.hangfire.io/en/latest/deployment-to-production/making-aspnet-app-always-running.html for details.</remarks>
    public class HangfireBootstrapper : IRegisteredObject, IDisposable
    {
        /// <summary>
        /// The instance of the bootstrapper.
        /// </summary>
        public static readonly HangfireBootstrapper Instance = new HangfireBootstrapper();

        /// <summary>
        /// Lock object to prevent multiple access.
        /// </summary>
        private readonly object _lockObject = new object();

        /// <summary>
        /// Whether or not the Hangfire service has been started.
        /// </summary>
        private bool _started;

        /// <summary>
        /// Server running background jobs.
        /// </summary>
        private BackgroundJobServer _backgroundJobServer;

        /// <summary>
        /// Initializes a new instance of the <see cref="HangfireBootstrapper"/> class.
        /// </summary>
        private HangfireBootstrapper()
        {
        }

        /// <summary>
        /// Starts an instance of the Hangfire service.
        /// </summary>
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

        /// <summary>
        /// Stops the instance of the Hangfire service.
        /// </summary>
        /// <param name="immediate">Whether to immeditely stop the instance.</param>
        public void Stop(bool immediate)
        {
            lock (_lockObject)
            {
                _backgroundJobServer?.Dispose();
                _backgroundJobServer = null;

                HostingEnvironment.UnregisterObject(this);
            }
        }

        /// <summary>
        /// Dispose the instance.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }


        /// <summary>
        /// Dispose the instance.
        /// </summary>
        /// <param name="disposing">Whether to dispose the instance</param>
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                _backgroundJobServer?.Dispose();
            }
        }

        /// <summary>
        /// Configures the settings for Hangfire.
        /// </summary>
        /// <remarks>Hangfire is OWIN based and is actually started in <see cref="HangfireDashboardStartup"/>.</remarks>
        private static void ConfigureHangfire()
        {
            // Store job configuration in CMS database.
            GlobalConfiguration.Configuration.UseSqlServerStorage("CmsContext");

            // Create a unique Ninject kernel for Hangfire, since it's can't use request based scopes used by the
            // standard kernel.
            var hangfireKernel = new StandardKernel();

            hangfireKernel.Load(typeof(HangfireBootstrapper).Assembly);
            hangfireKernel.Rebind<ClientContext>()
                .ToMethod(ninjectContext => CreateContext(hangfireKernel))
                .InTransientScope();
            hangfireKernel.Bind<CmsDbContext>()
                .ToSelf()
                .InBackgroundJobScope()
                .WithConstructorArgument("CmsContext");

            // Assign the kernel to Hangfire.
            GlobalConfiguration.Configuration.UseNinjectActivator(hangfireKernel);

            // Check and handle elapsed configurations every minute.
            RecurringJob.AddOrUpdate<IDocumentCollaborationService>(
                (collaborationService) =>
                collaborationService.ExtendElapsedCollaborations(), Cron.Minutely);

            // Check and handle elapsed silent procedures every minute.
            RecurringJob.AddOrUpdate<IImsDocumentService>(
                (documentService) =>
                documentService.CommentPeriodOrSilenceProcedureCheck(), Cron.Minutely);
        }

        /// <summary>
        /// Creates a new <see cref="ClientContext"/> using the current users SharePoint cookie.
        /// </summary>
        /// <param name="kernel">The kernel to get the <see cref="ILogger"/> from.</param>
        /// <returns>The created <see cref="ClientContext"/>.</returns>
        private static ClientContext CreateContext(StandardKernel kernel)
        {
            var clientContext = default(ClientContext);

            var loginName =
                WebConfigurationManager.AppSettings["SystemAccountUsername"];
            var password =
                WebConfigurationManager.AppSettings["SystemAccountPassword"];

            var sharePointFactory = new SharePointContextFactory(
                    loginName,
                    password,
                    kernel.Get<ILogger>());

            clientContext = sharePointFactory.GetSharePointContext();

            return clientContext;
        }
    }
}
