namespace Nato.Cms.Domain.Services.PermissionService.Exceptions
{
    /// <summary>
    /// Exception for when a user does not meet the group requirements of a document.
    /// </summary>
    public class GroupPermissionException : BasePermissionException
    {
        /// <summary>
        /// Exception thrown when a user is not in the correct group to view a document.
        /// </summary>
        /// <param name="message">Details for the exception.</param>
        public GroupPermissionException(string message)
            : base(message)
        {
        }
    }
}
