using System.Web.Mvc;

namespace Nato.Cms.Domain.Services.UrlService
{
    /// <summary>
    /// Url Service for use in Mvc projects
    /// </summary>
    public class MvcUrlService : IUrlService
    {
        /// <summary>
        /// Url helper 
        /// </summary>
        private readonly UrlHelper m_urlHelper;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="urlHelper">Url helper this class will use to create Urls</param>
        public MvcUrlService(UrlHelper urlHelper)
        {
            m_urlHelper = urlHelper;
        }

        /// <summary>
        /// Gets the absolute url for a controller action
        /// </summary>
        /// <param name="controller">Name of Controller</param>
        /// <param name="action">Name of action</param>
        /// <param name="routeValues">Additional route value</param>
        /// <returns>Absolute url</returns>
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
