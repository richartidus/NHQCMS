using System.Web.Mvc;

namespace Nato.Cms.Domain.Services.UrlService
{
    public class MvcUrlService : IUrlService
    {
        private readonly UrlHelper m_urlHelper;

        public MvcUrlService(UrlHelper urlHelper)
        {
            m_urlHelper = urlHelper;
        }

        public string GetAbsoluteUrl(string controller, string action, object routeValues = null)
        {
            var absoluteUrl = m_urlHelper.Action(action, controller, routeValues, "https");

            if (absoluteUrl != null)
            {
                absoluteUrl = absoluteUrl.Replace(" ", "%20");
            }
            
            return absoluteUrl;            
        }
    }
}
