using System;

namespace Nato.Cms.Domain.Services.UserService.Exceptions
{
    /// <summary>
    /// Exception thrown if a request is made that requires a user to be logged in to ASP.NET membership.
    /// </summary>
    [Serializable]
    public class UserNotLoggedInException : Exception
    {
        /// <summary>
        /// Thrown if a request is made that requires a user to be logged in to ASP.NET membership.
        /// </summary>
        public UserNotLoggedInException(string message)
            : base(message)
        {
        }
    }
}
