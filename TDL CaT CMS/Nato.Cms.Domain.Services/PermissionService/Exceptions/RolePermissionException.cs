namespace Nato.Cms.Domain.Services.PermissionService.Exceptions
{
    /// <summary>
    /// Exception for when an accounts role does not have the required permission.
    /// </summary>
    public class RolePermissionException : BasePermissionException
    {
        /// <summary>
        /// Exception thrown when an accounts role does not have the required permission.
        /// </summary>
        /// <param name="message">Details for the exception.</param>
        public RolePermissionException(string message) : base(message) { }
    }
}
