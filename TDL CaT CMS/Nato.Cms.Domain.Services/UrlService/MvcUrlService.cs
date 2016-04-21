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
        /// <param name="urlHelper">URL helper to use generate relative URLs to actions.</param>
        /// <param name="requestUri">URI of the request generating the URLs.</param>
        public MvcUrlService(UrlHelper urlHelper, Uri requestUri)
        {
            _urlHelper = urlHelper;
            _requestUri = requestUri;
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
            return $"{_requestUri.Scheme}://{_requestUri.Authority}{_urlHelper.Action(action, controller, routeValues)}"
                .Replace(" ", "%20");
        }
    }
}
