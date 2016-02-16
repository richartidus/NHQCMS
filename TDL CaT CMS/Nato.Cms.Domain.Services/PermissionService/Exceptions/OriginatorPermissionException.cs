namespace Nato.Cms.Domain.Services.PermissionService.Exceptions
{
    /// <summary>
    /// Exception for when a user does not meet the originator requirements of a document.
    /// </summary>
    public class OriginatorPermissionException : BasePermissionException
    {
        /// <summary>
        /// Exception thrown when a user is not from the same participating entity as a document owner.
        /// </summary>
        /// <param name="message">Details for the exception.</param>
        public OriginatorPermissionException(string message)
            : base(message)
        {
        }
    }
}
