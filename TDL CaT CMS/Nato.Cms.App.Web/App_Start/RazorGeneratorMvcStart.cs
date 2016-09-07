using System.Web;
using System.Web.Mvc;
using System.Web.WebPages;
using RazorGenerator.Mvc;

[assembly: WebActivatorEx.PostApplicationStartMethod(typeof(Nato.Cms.App.Web.RazorGeneratorMvcStart), "Start")]

namespace Nato.Cms.App.Web
{
    /// <summary>
    /// Configures use of the RazorGenerator view engine.
    /// </summary>
    /// <remarks>
    /// Added by the RazorGenerator library. Library pre-compiles views during build, allowing errors in .cshtml files
    /// to fail the build. Also uses the pre-compiled views when running the application, speeding up initial page
    /// loads. See https://github.com/RazorGenerator/RazorGenerator for more details.
    /// </remarks>
    public static class RazorGeneratorMvcStart
    {
        /// <summary>
        /// Configures the RazorGenerator view engine at start-up.
        /// </summary>
        public static void Start()
        {
            var engine = new PrecompiledMvcEngine(typeof(RazorGeneratorMvcStart).Assembly)
            {
                // This overrides the generated view if the .cshtml file is newer.
                UsePhysicalViewsIfNewer = HttpContext.Current.Request.IsLocal
            };

            // Adds the RazorGenerator view engine.
            ViewEngines.Engines.Insert(0, engine);

            // StartPage lookups are done by WebPages.
            VirtualPathFactoryManager.RegisterVirtualPathFactory(engine);
        }
    }
}
