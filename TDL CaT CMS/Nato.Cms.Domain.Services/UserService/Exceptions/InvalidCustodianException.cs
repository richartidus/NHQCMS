using System;

namespace Nato.Cms.Domain.Services.UserService.Exceptions
{
    /// <summary>
    /// Exception thrown when the user is not a Custodian of a group.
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
