using System.Web.Optimization;

namespace Nato.Cms.App.Web.App_Start
{
    /// <summary>
    /// Transforms less files
    /// </summary>
    public class LessTransform : IBundleTransform
    {
        public void Process(BundleContext context, BundleResponse response)
        {
            response.Content = dotless.Core.Less.Parse(response.Content);
            response.ContentType = "text/css";
        }
    }
}
