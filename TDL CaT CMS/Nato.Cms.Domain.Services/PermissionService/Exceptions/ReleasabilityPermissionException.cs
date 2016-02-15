namespace Nato.Cms.Domain.Services.PermissionService.Exceptions
{
    /// <summary>
    /// Exception for when a user does not meet the releasability requirements of a document.
    /// </summary>
    public class ReleasabilityPermissionException : BasePermissionException
    {
        /// <summary>
        /// Exception thrown when a user's nation does not have the releasability of a document.
        /// </summary>
        /// <param name="message">Details for the exception.</param>
        public ReleasabilityPermissionException(string message)
            : base(message)
        {
        }
    }
}
