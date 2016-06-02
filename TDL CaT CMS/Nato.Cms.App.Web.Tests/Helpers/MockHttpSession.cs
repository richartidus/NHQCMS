using System.Collections.Generic;
using System.Web;

namespace Nato.Cms.App.Web.Tests.Helpers
{
    /// <summary>
    /// Helper class for Mocking the HttpSession.
    /// </summary>
    public class MockHttpSession : HttpSessionStateBase
    {
        /// <summary>
        /// Storage of session key/values.
        /// </summary>
        private readonly Dictionary<string, object> _sessionStorage = new Dictionary<string, object>();

        /// <summary>
        /// When overridden in a derived class, gets or sets a session value by using the specified name.
        /// </summary>
        /// <returns>
        /// The session-state value that has the specified name, or null if the item does not exist.
        /// </returns>
        /// <param name="name">The key name of the session value.</param><exception cref="T:System.NotImplementedException">Always.</exception>
        public override object this[string name]
        {
            get { return _sessionStorage[name]; }
            set { _sessionStorage[name] = value; }
        }
    }
}
