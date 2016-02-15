using System.Web;
using System.Web.Optimization;

namespace Nato.Cms.App.Web.Helpers
{
    /// <summary>
    /// Extends CssRewriteUrlTransform to also work with virtual directories.
    /// Taken from http://stackoverflow.com/a/19765418.
    /// </summary>
    public class CssRewriteUrlTransformWrapper : IItemTransform
    {
        public string Process(string includedVirtualPath, string input)
        {
            return
                new CssRewriteUrlTransform().Process(
                    "~" + VirtualPathUtility.ToAbsolute(includedVirtualPath).Replace(" ", "%20"), 
                    input);
        }
    }
}
