namespace Nato.Cms.Domain.Services.PermissionService.Exceptions
{
    /// <summary>
    /// Exception for when an accounts role does not have the required permission.
    /// </summary>
    public class MissingPermissionException : BasePermissionException
    {
        /// <summary>
        /// Exception thrown when an accounts role does not have the required permission.
        /// </summary>
        /// <param name="message">Details for the exception.</param>
        public MissingPermissionException(string message)
            : base(message)
        {
        }
    }
}
