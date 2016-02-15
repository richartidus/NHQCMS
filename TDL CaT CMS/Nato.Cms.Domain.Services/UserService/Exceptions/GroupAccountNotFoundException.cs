using System;

namespace Nato.Cms.Domain.Services.UserService.Exceptions
{
    /// <summary>
    /// Exception thrown when the user does not have the requested account for a group.
    /// </summary>
    [Serializable]
    public class GroupAccountNotFoundException : Exception
    {
        public GroupAccountNotFoundException(string message)
            : base(message)
        {
        }
    }
}
