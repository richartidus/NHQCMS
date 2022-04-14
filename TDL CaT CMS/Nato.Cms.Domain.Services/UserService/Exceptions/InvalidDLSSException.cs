using System;

namespace Nato.Cms.Domain.Services.UserService.Exceptions
{
    /// <summary>
    /// Exception thrown when the user is not a Hod of a group.
    /// </summary>
    [Serializable]
    public class InvalidDLSSException : Exception
    {
        public InvalidDLSSException(string message)
            : base(message)
        {
        }
    }
}
