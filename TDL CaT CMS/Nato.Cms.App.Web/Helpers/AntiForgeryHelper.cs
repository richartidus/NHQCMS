using System;
using System.Linq;
using System.Web;
using System.Web.Helpers;

namespace Nato.Cms.App.Web.Helpers
{
    /// <summary>
    /// Helper for working with ASP.NETs Anti-XSRF tokens.
    /// </summary>
    public class AntiForgeryHelper
    {
        private readonly HttpRequestBase m_request;

        /// <summary>
        /// The current anti-forgery cookie token.
        /// </summary>
        private HttpCookie m_oldCookieToken;

        /// <summary>
        /// Initializes a new instance of the <see cref="AntiForgeryHelper"/> class.
        /// </summary>
        /// <param name="request">The request context the token is for.</param>
        public AntiForgeryHelper(HttpRequestBase request)
        {
            m_request = request;
            m_oldCookieToken = m_request.Cookies[AntiForgeryConfig.CookieName];
        }

        public void ValidateAntiForgeryToken()
        {
            if (m_oldCookieToken == null)
            {
                throw new Exception("Cookie token is not set.");
            }

            var submittedToken = m_request.Headers[GetHeaderName()];

            AntiForgery.Validate(GetOldCookieTokenValue(), submittedToken);
        }

        public string GetFormToken()
        {
            var newCookieToken = default(string);
            var formToken = default(string);

            AntiForgery.GetTokens(GetOldCookieTokenValue(), out newCookieToken, out formToken);

            if (newCookieToken != null)
            {
                UpdateOldCookieTokenWithNewToken(newCookieToken);
            }

            return formToken;
        }

        public string GetHeaderName()
        {
            return "X-" + GetHeaderSafeString(AntiForgeryConfig.CookieName);
        }

        private string GetHeaderSafeString(string unsafeString)
        {
            return new string(unsafeString.Where(char.IsLetter).ToArray());
        }

        private string GetOldCookieTokenValue()
        {
            return m_oldCookieToken == null ? null : m_oldCookieToken.Value;
        }

        private void UpdateOldCookieTokenWithNewToken(string newCookieToken)
        {
            var newCookie = new HttpCookie(AntiForgeryConfig.CookieName, newCookieToken);

            m_request.Cookies.Add(newCookie);
            m_oldCookieToken = newCookie;
        }
    }
}
