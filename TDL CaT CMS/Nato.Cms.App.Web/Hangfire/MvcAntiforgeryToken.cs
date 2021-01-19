using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using Hangfire.Dashboard.Owin;

namespace Nato.Cms.App.Web.Hangfire
{
    /// <summary>
    /// Class for generating antiforgery tokens for hangfire.
    /// </summary>
    public class MvcAntiforgeryToken : IOwinDashboardAntiforgery
    {
        private readonly string _headerName = "X-CSRF-Token";

        /// <inheritdoc/>
        string IOwinDashboardAntiforgery.HeaderName => _headerName;

        /// <summary>
        /// Method for generating an antiforgery token.
        /// </summary>
        /// <param name="environment">A dictionary representing the environment.</param>
        /// <returns>An antiforgery form token</returns>
        public string GetToken(IDictionary<string, object> environment)
        {
            AntiForgery.GetTokens(GetCookieToken(), out var cookie, out var formToken);

            if (!string.IsNullOrEmpty(cookie))
            {
                HttpContext.Current.Response.SetCookie(new HttpCookie(
                    AntiForgeryConfig.CookieName,
                    cookie));
            }

            return formToken;
        }

        /// <summary>
        /// Method for generating an antiforgery token.
        /// </summary>
        /// <param name="environment">A dictionary representing the environment.</param>
        /// <returns>A value indicating the success or otherwise of the validation</returns>
        public bool ValidateRequest(IDictionary<string, object> environment)
        {
            try
            {
                if (HttpContext.Current.Request.HttpMethod.Equals("POST", StringComparison.OrdinalIgnoreCase))
                {
                    AntiForgery.Validate(GetCookieToken(), GetHeaderToken());
                }

                return true;
            }
            catch (HttpAntiForgeryException)
            {
                return false;
            }
        }

        private string GetHeaderToken()
        {
            return HttpContext.Current.Request.Headers[_headerName];
        }

        private string GetCookieToken()
        {
            var cookie = HttpContext.Current.Request.Cookies[AntiForgeryConfig.CookieName];

            return cookie != null && !string.IsNullOrEmpty(cookie.Value) ? cookie.Value : null;
        }
    }
}