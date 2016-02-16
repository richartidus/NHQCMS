using System;

namespace Nato.Cms.Domain.Services.UserService.Exceptions
{
    /// <summary>
    /// Exception thrown when the user already has an account in a group.
    /// </summary>
    [Serializable]
    public class GroupAccountExistsException : Exception
    {
        public GroupAccountExistsException(string message)
            : base(message)
        {
        }
    }
}
