using System;

namespace Nato.Cms.Domain.Services.UserService.Exceptions
{
    /// <summary>
    /// Exception thrown when the user already has an account in a group.
    /// </summary>
    [Serializable]
    public class InvalidCustodianException : Exception
    {
        public InvalidCustodianException(string message)
            : base(message)
        {
        }
    }
}
