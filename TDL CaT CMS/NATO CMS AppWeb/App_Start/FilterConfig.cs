using Nato.Cms.App.Web.Filters;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
            filters.Add(new SharePointAuthorizeFilter());
        }
    }
}
