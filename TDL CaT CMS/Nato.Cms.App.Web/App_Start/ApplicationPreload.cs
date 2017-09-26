using System;
using System.Web.Hosting;

namespace Nato.Cms.App.Web.App_Start
{
    /// <summary>
    /// Logic to preload the application. Called via Windows Process Activation.
    /// </summary>
    public class ApplicationPreload : IProcessHostPreloadClient
    {
        /// <summary>
        /// Preload the application.
        /// </summary>
        /// <param name="parameters">Parameters passed to preload command.</param>
        public void Preload(string[] parameters)
        {
            HangfireBootstrapper.Instance.Start();
        }
    }
}