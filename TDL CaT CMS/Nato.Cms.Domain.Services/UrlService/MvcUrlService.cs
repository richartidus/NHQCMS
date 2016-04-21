using System;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.Domain.Services.UrlService
{
    /// <summary>
    /// Generates URLs within MVC projects.
    /// </summary>
    public class MvcUrlService : IUrlService
    {
        /// <summary>
        /// MVC <see cref="UrlHelper"/> for the current request context.
        /// </summary>
        private readonly UrlHelper _urlHelper;

        /// <summary>
        /// The URI of the request from which the URLs are being generated from.
        /// </summary>
        private readonly Uri _requestUri;

        /// <summary>
        /// Initializes a new instance of the <see cref="MvcUrlService"/> class.
        /// </summary>
        /// <param name="httpRequest">Request within which the URLs will be generated.</param>
        public MvcUrlService(HttpRequest httpRequest)
        {
            _urlHelper = new UrlHelper(httpRequest.RequestContext);
            _requestUri = httpRequest.Url;
        }

        /// <summary>
        /// Gets the absolute URL for a controller action.
        /// </summary>
        /// <param name="controller">Name of controller.</param>
        /// <param name="action">Name of action.</param>
        /// <param name="routeValues">Additional route values.</param>
        /// <returns>Absolute URL.</returns>
        public string GetAbsoluteUrl(string controller, string action, object routeValues = null)
        {
            var absoluteUrl =
                $"{_requestUri.Scheme}://{_requestUri.Authority}{_urlHelper.Action(action, controller, routeValues)}";

            if (absoluteUrl != null)
            {
                absoluteUrl = absoluteUrl.Replace(" ", "%20");
            }

            return absoluteUrl;
        }
    }
}
