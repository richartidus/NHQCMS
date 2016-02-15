using System.Linq;
using System.Web.Optimization;

namespace Nato.Cms.App.Web.Helpers
{
    /// <summary>
    /// Extensions for the ASP.NET MVC Bundle class.
    /// Based on http://stackoverflow.com/a/28592592.
    /// </summary>
    public static class BundleExtensions
    {
        /// <summary>
        /// Applies the CssRewriteUrlTransform to every path in the array.
        /// </summary>      
        public static Bundle IncludeWithCssRewriteUrlTransform(this Bundle bundle, params string[] virtualPaths)
        {
            //Ensure we add CssRewriteUrlTransform to turn relative paths (to images, etc.) in the CSS files into absolute paths.
            //Otherwise, you end up with 404s as the bundle paths will cause the relative paths to be off and not reach the static files.

            if (virtualPaths.Any())
            {
                virtualPaths.ToList().ForEach(path =>
                {
                    bundle.Include(path, new CssRewriteUrlTransformWrapper());
                });
            }

            return bundle;
        }
    }
}