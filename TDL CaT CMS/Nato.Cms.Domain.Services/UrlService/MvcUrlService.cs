using System;
using System.Web.Mvc;

namespace Nato.Cms.Domain.Services.UrlService
{
    /// <summary>
    /// Generates URLs within MVC projects.
    /// </summary>
    public class MvcUrlService : IUrlService
    {
        /// <summary>
        /// URL the root of the web is hosted at.
        /// </summary>
        private readonly Uri _rootUri;

        /// <summary>
        /// MVC <see cref="UrlHelper"/> for the current request context.
        /// </summary>
        private readonly UrlHelper _urlHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="MvcUrlService"/> class.
        /// </summary>
        /// <param name="rootUri">URI to the root of the application.</param>
        /// <param name="urlHelper">URL helper to use generate relative URLs to actions.</param>
        public MvcUrlService(Uri rootUri, UrlHelper urlHelper)
        {
            _rootUri = rootUri;
            _urlHelper = urlHelper;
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
            return $"{_rootUri}{_urlHelper.Action(action, controller, routeValues)}"
                .Replace(" ", "%20");
        }
    }
}
